using System;
using System.IO;
using System.Linq;
using LostInSpace.Core;
using LostInSpace.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

// Short integration run using a separate virtual keyboard. Real keyboard bindings stay intact.
internal static class CameraTestPlayValidation
{
    private const string Prefix = "LostInSpace.Stage03.Play.";
    private const string RequestPath = "Library/LostInSpace.Stage03.play-request";

    [InitializeOnLoadMethod]
    private static void Initialize()
    {
        EditorApplication.playModeStateChanged += OnMode;
        EditorApplication.update += Tick;
        EditorApplication.delayCall += () =>
        {
            if (!File.Exists(RequestPath) || EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete(RequestPath);
            Run();
        };
    }

    [MenuItem("Tools/Lost in Space/Run Camera Test Play Validation")]
    public static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (SceneManager.sceneCount != 1 || SceneManager.GetActiveScene().isDirty ||
            string.IsNullOrEmpty(SceneManager.GetActiveScene().path))
        {
            Debug.LogWarning("Play validation requires one saved, unmodified scene. Save your work first.");
            return;
        }
        SessionState.SetString(Prefix + "previous", SceneManager.GetActiveScene().path);
        SessionState.SetBool(Prefix + "active", true);
        SessionState.SetString(Prefix + "report", "Stage 03 Play Mode integration checks\n");
        SessionState.SetInt(Prefix + "respawns", 0);
        EditorSceneManager.OpenScene(CameraTestBuilder.ScenePath);
        EditorApplication.EnterPlaymode();
    }

    private static void OnMode(PlayModeStateChange state)
    {
        if (!SessionState.GetBool(Prefix + "active", false)) return;
        if (state == PlayModeStateChange.EnteredPlayMode)
        {
            var keyboard = InputSystem.AddDevice<Keyboard>("CameraTestVirtualKeyboard");
            SessionState.SetInt(Prefix + "keyboard", keyboard.deviceId);
            UnityEngine.Object.FindAnyObjectByType<OrionRespawn>().Respawned += OnRespawn;
            var camera = UnityEngine.Object.FindAnyObjectByType<CameraFollow2D>();
            camera.GetComponent<Camera>().aspect = 16f / 9f;
            camera.SnapToTarget();
            SessionState.SetFloat(Prefix + "start", Time.unscaledTime);
            Phase(0);
        }
        if (state == PlayModeStateChange.ExitingPlayMode)
        {
            var keyboard = InputSystem.GetDeviceById(SessionState.GetInt(Prefix + "keyboard", -1));
            if (keyboard != null) InputSystem.RemoveDevice(keyboard);
        }
        if (state == PlayModeStateChange.EnteredEditMode)
        {
            SessionState.SetBool(Prefix + "active", false);
            string path = SessionState.GetString(Prefix + "previous", "");
            if (!string.IsNullOrEmpty(path)) EditorSceneManager.OpenScene(path);
        }
    }

    private static void OnRespawn()
    {
        var actor = UnityEngine.Object.FindAnyObjectByType<OrionRespawn>();
        var body = actor.GetComponent<Rigidbody2D>();
        var camera = UnityEngine.Object.FindAnyObjectByType<CameraFollow2D>();
        bool clean = body.linearVelocity == Vector2.zero && body.angularVelocity == 0 && body.gravityScale == 3 &&
            Vector2.Distance(actor.transform.position, actor.SpawnPoint.position) < 0.01f &&
            Vector2.Distance(camera.transform.position, camera.Constrain((Vector2)actor.transform.position + Vector2.up)) < 0.01f;
        SessionState.SetBool(Prefix + "cleanRespawn", clean);
        SessionState.SetInt(Prefix + "respawns", SessionState.GetInt(Prefix + "respawns", 0) + 1);
    }

    private static void Phase(int value)
    {
        SessionState.SetInt(Prefix + "phase", value);
        SessionState.SetFloat(Prefix + "phaseTime", Time.unscaledTime);
        var actor = UnityEngine.Object.FindAnyObjectByType<OrionRespawn>();
        SessionState.SetFloat(Prefix + "x", actor.transform.position.x);
        SessionState.SetFloat(Prefix + "cameraX", UnityEngine.Object.FindAnyObjectByType<CameraFollow2D>().transform.position.x);
    }

    private static void Tick()
    {
        if (!SessionState.GetBool(Prefix + "active", false) || !EditorApplication.isPlaying || EditorApplication.isPaused) return;
        var keyboard = InputSystem.GetDeviceById(SessionState.GetInt(Prefix + "keyboard", -1)) as Keyboard;
        if (keyboard == null) return;
        try
        {
            if (Time.unscaledTime - SessionState.GetFloat(Prefix + "start", Time.unscaledTime) > 30)
                throw new InvalidOperationException("Play validation timed out.");
            var actor = UnityEngine.Object.FindAnyObjectByType<OrionRespawn>();
            var body = actor.GetComponent<Rigidbody2D>();
            var movement = actor.GetComponent<OrionController>();
            var camera = UnityEngine.Object.FindAnyObjectByType<CameraFollow2D>();
            int phase = SessionState.GetInt(Prefix + "phase", 0);
            float elapsed = Time.unscaledTime - SessionState.GetFloat(Prefix + "phaseTime", Time.unscaledTime);
            Key[] keys = Array.Empty<Key>();
            switch (phase)
            {
                case 0:
                    if (elapsed > 0.5f) Phase(1);
                    break;
                case 1:
                    keys = new[] { Key.D };
                    if (elapsed > 1)
                    {
                        Assert(body.position.x - SessionState.GetFloat(Prefix + "x", 0) > 3.2f, "Walking retained");
                        Assert(camera.transform.position.x > SessionState.GetFloat(Prefix + "cameraX", 0) + 2,
                            "Horizontal follow: " + SessionState.GetFloat(Prefix + "cameraX", 0) + " -> " + camera.transform.position.x);
                        Pass("Walking and horizontal camera follow"); Phase(2);
                    }
                    break;
                case 2:
                    keys = new[] { Key.D, Key.LeftShift };
                    if (elapsed > 0.8f)
                    {
                        Assert(body.position.x - SessionState.GetFloat(Prefix + "x", 0) > 4.5f, "Running retained");
                        Pass("Running"); Phase(3);
                    }
                    break;
                case 3:
                    keys = new[] { Key.Space };
                    if (elapsed > 0.3f)
                    {
                        Assert(body.position.y > 2 && camera.transform.position.y > 2.1f, "Vertical follow during jump");
                        Pass("Jumping and vertical camera follow"); Phase(4);
                    }
                    break;
                case 4:
                    if (elapsed > 0.8f) Phase(5);
                    break;
                case 5:
                    keys = new[] { Key.D, Key.LeftShift };
                    if (elapsed > 2.1f)
                    {
                        Assert(SessionState.GetInt(Prefix + "respawns", 0) > 0 && SessionState.GetBool(Prefix + "cleanRespawn", false),
                            "Actual pit trigger respawn and camera snap");
                        Pass("Actual pit trigger, respawn reset and immediate camera snap");
                        movement.ResetMovementState();
                        body.position = new Vector2(44, 0.9f);
                        actor.transform.position = new Vector3(44, 0.9f, 0);
                        Physics2D.SyncTransforms();
                        camera.SnapToTarget();
                        Phase(6);
                        keys = Array.Empty<Key>();
                    }
                    break;
                case 6:
                    if (elapsed > 0.4f) Phase(7);
                    break;
                case 7:
                    keys = new[] { Key.W };
                    if (elapsed > 2.2f)
                    {
                        Assert(movement.IsClimbing && body.gravityScale == 0 && body.position.y > 6.8f && camera.transform.position.y > 6,
                            "Climbing and camera follow");
                        Pass("Ladder climbing and vertical camera follow"); Phase(8);
                    }
                    break;
                case 8:
                    keys = new[] { Key.D };
                    if (elapsed > 0.8f)
                    {
                        Assert(!movement.IsClimbing && body.gravityScale == 3, "Leaving ladder restores gravity");
                        Pass("Ladder exit restores gravity");
                        Finish(null);
                    }
                    break;
            }
            if (keyboard.added) InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
        }
        catch (Exception error) { Finish(error.Message); }
    }

    private static void Assert(bool condition, string description)
    {
        if (!condition) throw new InvalidOperationException(description);
    }
    private static void Pass(string description)
    {
        SessionState.SetString(Prefix + "report", SessionState.GetString(Prefix + "report", "") + description + ": PASS\n");
    }
    private static void Finish(string error)
    {
        Directory.CreateDirectory("Logs");
        string report = SessionState.GetString(Prefix + "report", "") + (error == null ? "RESULT: PASS\n" : "RESULT: FAIL — " + error + "\n");
        File.WriteAllText("Logs/Stage03PlayValidation.txt", report);
        if (error != null) Debug.LogError("Stage 03 Play validation failed: " + error);
        else Debug.Log("Stage 03 Play validation passed. See Logs/Stage03PlayValidation.txt.");
        EditorApplication.ExitPlaymode();
    }
}
