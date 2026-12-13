using System;
using System.IO;
using System.Linq;
using LostInSpace.Core;
using LostInSpace.Player;
using LostInSpace.Enemies;
using LostInSpace.Environment;
using LostInSpace.Collectibles;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

internal static class EnemyTestValidation
{
    [MenuItem("Tools/Lost in Space/Validate Enemy Test")]
    public static void Run()
    {
        var scene = EditorSceneManager.OpenPreviewScene(EnemyTestBuilder.ScenePath);
        try
        {
            var all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Component>(true)).ToArray();
            Check(all.OfType<SlimePatrol2D>().Count() == 2, "Two slimes");
            Check(all.OfType<DronePatrol2D>().Count() == 2, "Two drones");
            Check(all.OfType<Sentry2D>().Count() == 2, "Two sentries");
            Check(all.OfType<TimedLaser2D>().Count() == 2, "Two lasers");
            Check(all.OfType<MovingPlatform2D>().Count() == 2, "Two moving platforms");
            Check(all.OfType<EnergyCell>().Count() == 10 && all.OfType<EnergyCell>().Select(c => c.PersistentId).Distinct().Count() == 10, "Ten unique cells");
            Check(all.OfType<Checkpoint2D>().Count() == 2, "Two checkpoints");
            foreach (var body in all.OfType<Rigidbody2D>().Where(b => b.GetComponent<OrionController>() == null))
                Check(body.bodyType == RigidbodyType2D.Kinematic && body.interpolation == RigidbodyInterpolation2D.Interpolate, "Kinematic interpolated movers");
            foreach (var sentry in all.OfType<Sentry2D>())
            {
                var data = new SerializedObject(sentry);
                foreach (string field in new[] { "session", "relevanceCamera", "projectilePrefab" })
                    Check(data.FindProperty(field).objectReferenceValue != null, "Sentry reference " + field);
                Check(data.FindProperty("fireInterval").floatValue == 2.5f && data.FindProperty("warningDuration").floatValue == 0.5f, "Sentry defaults");
            }
            var respawn = all.OfType<OrionRespawn>().Single(); Physics2D.SyncTransforms();
            Check(respawn.TryFindSafePosition(respawn.SpawnPoint.position, out _), "Safe origin");
            foreach (var cp in all.OfType<Checkpoint2D>()) Check(respawn.TryFindSafePosition(cp.SafeSpawn.position, out _), "Safe checkpoint");
            Check(!respawn.TryFindSafePosition(new Vector2(90, 0.9f), out _), "Inactive laser rejected as spawn");
            Check(!respawn.TryFindSafePosition(new Vector2(10, 2.9f), out _), "Slime overlap rejected as spawn");
            Check(!respawn.TryFindSafePosition(new Vector2(107, 1.1f), out _), "Moving support rejected as checkpoint");
            Check(!respawn.TryFindSafePosition(new Vector2(71, 0.9f), out _), "Sentry roof rejected as checkpoint support");
            foreach (string name in new[] { "Enemies/Slime", "Enemies/Drone", "Enemies/Sentry", "Enemies/EnergyProjectile", "Environment/LaserBarrier", "Environment/MovingPlatform" })
                Check(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/" + name + ".prefab") != null, "Reusable prefab " + name);
            File.WriteAllText("Logs/Stage05Validation.txt", "RESULT: PASS\nTwo of each enemy, two lasers/platforms, 10 unique cells, checkpoints, configured references/defaults, interpolated kinematic motion, safe checkpoints/origin, dangerous or moving spawns rejected, six prefabs.\n");
            Debug.Log("Stage 05 structural validation PASS.");
        }
        finally { EditorSceneManager.ClosePreviewScene(scene); }
    }
    internal static void Check(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
}
