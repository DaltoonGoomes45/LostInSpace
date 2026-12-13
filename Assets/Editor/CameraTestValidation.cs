using System;
using System.IO;
using System.Linq;
using System.Reflection;
using LostInSpace.Core;
using LostInSpace.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// Deterministic Editor checks on a disposable preview scene. No user's scene is saved.
internal static class CameraTestValidation
{
    private const BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;

    [MenuItem("Tools/Lost in Space/Validate Camera Test")]
    public static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        Scene preview = EditorSceneManager.OpenPreviewScene(CameraTestBuilder.ScenePath);
        string report = "Stage 03 checks — Unity " + Application.unityVersion + "\n";
        try
        {
            var roots = preview.GetRootGameObjects();
            var actors = roots.SelectMany(r => r.GetComponentsInChildren<OrionRespawn>(true)).ToArray();
            var cameras = roots.SelectMany(r => r.GetComponentsInChildren<CameraFollow2D>(true)).ToArray();
            var zones = roots.SelectMany(r => r.GetComponentsInChildren<RespawnZone2D>(true)).ToArray();
            Check(actors.Length == 1 && cameras.Length == 1 && zones.Length == 4, "Unique actor/camera and four zones");
            Check(roots.SelectMany(r => r.GetComponentsInChildren<OrionLadder>(true)).Count() == 2, "Two ladders");
            Check(roots.SelectMany(r => r.GetComponentsInChildren<Light2D>(true)).Count(l => l.lightType == Light2D.LightType.Global) == 1,
                "One Global Light 2D");
            Check(zones.All(z => z.GetComponent<BoxCollider2D>().isTrigger), "Respawn zones are triggers");
            var respawn = actors[0];
            var follow = cameras[0];
            var view = follow.GetComponent<Camera>();
            var body = respawn.GetComponent<Rigidbody2D>();
            var controller = respawn.GetComponent<OrionController>();
            var input = respawn.GetComponent<OrionInput>();
            Check(follow.Target == respawn.transform && respawn.SpawnPoint != null, "Target and spawn references");
            Check(body.interpolation == RigidbodyInterpolation2D.Interpolate, "Interpolated player");
            report += "Scene structure/references: PASS\n";

            foreach (float aspect in new[] { 16f / 9f, 4f / 3f, 21f / 9f, 9f / 16f })
            {
                view.aspect = aspect;
                Vector2 low = follow.Constrain(new Vector2(-1000, -1000));
                Vector2 high = follow.Constrain(new Vector2(1000, 1000));
                Check(Mathf.Abs(low.x - (-6 + 5 * aspect)) < 0.001f && Mathf.Abs(low.y - -2) < 0.001f,
                    "Viewport lower bounds " + aspect);
                Check(Mathf.Abs(high.x - (90 - 5 * aspect)) < 0.001f && Mathf.Abs(high.y - 15) < 0.001f,
                    "Viewport upper bounds " + aspect);
            }
            view.aspect = 100;
            Check(Mathf.Abs(follow.Constrain(Vector2.zero).x - 42) < 0.001f, "Viewport larger than world centers");
            view.aspect = 16f / 9f;
            report += "Camera viewport bounds at 16:9, 4:3, 21:9, 9:16 and oversized viewport: PASS\n";

            Physics2D.SyncTransforms();
            Vector2 spawn = respawn.SpawnPoint.position;
            Check(respawn.TryFindSafePosition(spawn, out Vector2 safe) && Vector2.Distance(spawn, safe) < 0.001f,
                "Initial spawn has support and clearance");
            var obstacle = new GameObject("Temporary validation obstacle");
            SceneManager.MoveGameObjectToScene(obstacle, preview);
            obstacle.transform.position = spawn + Vector2.up * 1.5f;
            obstacle.layer = LayerMask.NameToLayer("Ground");
            obstacle.AddComponent<BoxCollider2D>().size = new Vector2(3, 6);
            Physics2D.SyncTransforms();
            Check(!respawn.TryFindSafePosition(spawn, out _), "Obstructed spawn is rejected");
            UnityEngine.Object.DestroyImmediate(obstacle);
            Physics2D.SyncTransforms();
            Check(!respawn.TryFindSafePosition(new Vector2(19, 0.9f), out _), "Unsupported pit spawn is rejected");
            report += "Spawn safety: supported origin accepted; obstructed/unsupported destinations rejected: PASS\n";

            // Invoke the actual reset path with deliberately dirty state; this is not a Play Mode test.
            Invoke(controller, "Awake");
            Invoke(respawn, "Awake");
            Set(controller, "bufferRemaining", 0.15f);
            Set(controller, "coyoteRemaining", 0.12f);
            Set(controller, "jumpAvailable", true);
            Set(controller, "<IsClimbing>k__BackingField", true);
            Set(input, "jumpQueued", true);
            body.gravityScale = 0;
            body.linearVelocity = new Vector2(7, -20);
            body.angularVelocity = 90;
            body.position = new Vector2(19, -3);
            respawn.transform.position = new Vector3(19, -3, 0);
            Set(follow, "velocity", new Vector2(20, -10));
            Set(follow, "lead", 1.5f);
            bool notified = false;
            respawn.Respawned += () => notified = true;
            respawn.RequestRespawn();
            Invoke(respawn, "FixedUpdate");
            Check(notified && Vector2.Distance(body.position, spawn) < 0.001f, "Respawn teleports and notifies");
            Check(body.linearVelocity == Vector2.zero && Mathf.Abs(body.angularVelocity) < 0.001f && body.gravityScale == 3,
                "Respawn resets velocity, angular velocity and gravity");
            Check(!controller.IsClimbing && !input.ConsumeJump() && !(bool)Get(controller, "jumpAvailable") &&
                (float)Get(controller, "bufferRemaining") == 0 && (float)Get(controller, "coyoteRemaining") == 0,
                "Residual climb/jump state cleared");
            Check((bool)Get(input, "suppressJumpUntilRelease"), "Held jump must be released after respawn");
            Check(Vector2.Distance(follow.transform.position, follow.Constrain(spawn + Vector2.up)) < 0.001f &&
                (Vector2)Get(follow, "velocity") == Vector2.zero && (float)Get(follow, "lead") == 0,
                "Camera snapped and smoothing reset");
            Invoke(respawn, "FixedUpdate");
            Check(body.interpolation == RigidbodyInterpolation2D.Interpolate, "Interpolation restored");
            report += "Actual respawn/reset code invoked in Editor: position, velocities, gravity, jump/climb state, camera snap, event and interpolation: PASS\n";
            report += "Play Mode gameplay, trigger dispatch and visual smoothing: NOT EXECUTED.\n";
        }
        catch (Exception error)
        {
            report += "FAIL: " + error + "\n";
            throw;
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(preview);
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/Stage03Validation.txt", report);
        }
        Debug.Log("Stage 03 automated Editor checks passed. See Logs/Stage03Validation.txt.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
    private static void Invoke(object target, string method) { target.GetType().GetMethod(method, PrivateInstance).Invoke(target, null); }
    private static void Set(object target, string field, object value) { target.GetType().GetField(field, PrivateInstance).SetValue(target, value); }
    private static object Get(object target, string field) { return target.GetType().GetField(field, PrivateInstance).GetValue(target); }
}
