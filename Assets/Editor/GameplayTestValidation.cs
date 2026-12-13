using System;
using System.IO;
using System.Linq;
using LostInSpace.Core;
using LostInSpace.Player;
using LostInSpace.Collectibles;
using LostInSpace.Environment;
using LostInSpace.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

internal static class GameplayTestValidation
{
    [MenuItem("Tools/Lost in Space/Validate Gameplay Test")]
    public static void Run()
    {
        var scene = EditorSceneManager.OpenPreviewScene(GameplayTestBuilder.ScenePath);
        try
        {
            var all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Component>(true)).ToArray();
            Check(all.OfType<OrionHealth>().Count() == 1, "One health component");
            var cells = all.OfType<EnergyCell>().ToArray();
            Check(cells.Length == 10 && cells.Select(c => c.PersistentId).Distinct().Count() == 10, "Ten unique cells");
            Check(all.OfType<Checkpoint2D>().Count() == 2, "Two checkpoints");
            Check(all.OfType<ContactDamage2D>().Count() == 4, "Four spike obstacles");
            Check(all.OfType<GameplayHUD>().Count() == 1, "HUD");
            var scaler = all.OfType<CanvasScaler>().Single();
            Check(scaler.referenceResolution == new Vector2(1920, 1080) && scaler.uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize, "Responsive canvas");
            var respawn = all.OfType<OrionRespawn>().Single();
            Physics2D.SyncTransforms();
            Check(respawn.TryFindSafePosition(respawn.SpawnPoint.position, out _), "Safe initial spawn");
            foreach (var checkpoint in all.OfType<Checkpoint2D>())
                Check(respawn.TryFindSafePosition(checkpoint.SafeSpawn.position, out var safe) && Vector2.Distance(safe, checkpoint.SafeSpawn.position) < 0.05f, "Safe checkpoint");
            var progress = new RunProgress();
            Check(progress.Collect("a", 100) && !progress.Collect("a", 100) && progress.Score == 100 && progress.Collected == 1, "Run data deduplication");
            File.WriteAllText("Logs/Stage04Validation.txt", "PASS: scene structure, 10 unique cells, 2 supported checkpoints, 4 obstacles, HUD 1920x1080, safe spawn, score deduplication.\n");
            Debug.Log("Stage 04 structural validation PASS.");
        }
        finally { EditorSceneManager.ClosePreviewScene(scene); }
    }
    internal static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
