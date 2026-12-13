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
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
internal static class GameplayTestPlayValidation
{
    private const string Key = "LostInSpace.Stage04.Play.";
    private static int phase;
    private static float phaseTime;
    private static float started;
    private static string report;
    private static EnergyCell collected;
    private static int healthEvents;
    private static int respawns;
    [InitializeOnLoadMethod]
    private static void Init()
    {
        EditorApplication.playModeStateChanged += OnMode;
        EditorApplication.update += Tick;
        EditorApplication.delayCall += () =>
        {
            if (!File.Exists("Library/LostInSpace.Stage04.play-request") || EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete("Library/LostInSpace.Stage04.play-request"); Run();
        };
    }
    [MenuItem("Tools/Lost in Space/Run Gameplay Test Play Validation")]
    public static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (SceneManager.sceneCount != 1 || SceneManager.GetActiveScene().isDirty) { Debug.LogWarning("Save the current scene before validation."); return; }
        SessionState.SetString(Key + "previous", SceneManager.GetActiveScene().path);
        SessionState.SetBool(Key + "active", true);
        EditorSceneManager.OpenScene(GameplayTestBuilder.ScenePath);
        EditorApplication.EnterPlaymode();
    }
    private static void OnMode(PlayModeStateChange mode)
    {
        if (!SessionState.GetBool(Key + "active", false)) return;
        if (mode == PlayModeStateChange.EnteredPlayMode)
        {
            started = Time.realtimeSinceStartup; report = "Stage 04 Play Mode integration\n";
            healthEvents = respawns = 0; collected = null; Next(0);
        }
        if (mode == PlayModeStateChange.EnteredEditMode)
        {
            SessionState.SetBool(Key + "active", false);
            var previous = SessionState.GetString(Key + "previous", "");
            if (!string.IsNullOrEmpty(previous)) EditorSceneManager.OpenScene(previous);
        }
    }
    private static void Next(int value) { phase = value; phaseTime = Time.realtimeSinceStartup; }
    private static void Pass(string text) { report += "PASS: " + text + "\n"; }
    private static void Check(bool value, string text) { GameplayTestValidation.Check(value, text); }
    private static void Move(OrionHealth health, Vector2 position)
    {
        health.GetComponent<OrionController>().ResetMovementState();
        health.GetComponent<Rigidbody2D>().position = position;
        health.transform.position = position;
        Physics2D.SyncTransforms();
    }
    private static void Tick()
    {
        if (!SessionState.GetBool(Key + "active", false) || !EditorApplication.isPlaying || EditorApplication.isPaused) return;
        try
        {
            if (Time.realtimeSinceStartup - started > 40) throw new Exception("Timed out at phase " + phase);
            var session = UnityEngine.Object.FindAnyObjectByType<GameplaySession>();
            if (session == null) return;
            var health = session.Player;
            var respawn = health.GetComponent<OrionRespawn>();
            var hud = UnityEngine.Object.FindAnyObjectByType<GameplayHUD>();
            float elapsed = Time.realtimeSinceStartup - phaseTime;
            switch (phase)
            {
                case 0:
                    if (elapsed < 0.6f) break;
                    Check(health.Lives == 3 && session.Progress.Score == 0 && hud.LivesText == "VIDAS  3 / 3" && hud.CellsText == "CÉLULAS  0 / 10", "Initial state/HUD");
                    health.LivesChanged += (a, b) => healthEvents++;
                    respawn.Respawned += () => respawns++;
                    collected = UnityEngine.Object.FindObjectsByType<EnergyCell>().OrderBy(c => c.PersistentId).First();
                    Move(health, collected.transform.position); Next(1); break;
                case 1:
                    if (elapsed < 0.3f) break;
                    Check(!collected.gameObject.activeSelf && session.Progress.Score == 100 && session.Progress.Collected == 1, "Trigger collection");
                    Check(!collected.TryCollect(health) && session.Progress.Score == 100 && hud.ScoreText == "PONTOS  0100" && hud.CellsText == "CÉLULAS  1 / 10", "Duplicate collection and HUD");
                    Pass("3 initial lives; actual collection trigger; 100 points; duplicate rejection; event HUD");
                    Move(health, new Vector2(9, 0.8f)); Next(2); break;
                case 2:
                    if (elapsed < 0.25f) break;
                    Check(health.Lives == 2 && healthEvents == 1 && health.IsInvulnerable && !health.TakeDamage(), "Contact damage invulnerability");
                    Move(health, new Vector2(5, 0.9f)); Next(3); break;
                case 3:
                    if (elapsed < 0.5f) break;
                    Check(health.Lives == 2 && health.IsInvulnerable && !health.TakeDamage(), "Invulnerability before 1.5s");
                    Pass("Actual spikes cause one damage; repeated contact rejected during invulnerability"); Next(4); break;
                case 4:
                    if (elapsed < 1.1f) break;
                    Check(!health.IsInvulnerable, "Invulnerability expires");
                    var checkpoints = UnityEngine.Object.FindObjectsByType<Checkpoint2D>().OrderBy(c => c.transform.position.x).ToArray();
                    Move(health, new Vector2(35, 0.9f)); Next(5); break;
                case 5:
                    if (elapsed < 0.25f) break;
                    Check(Mathf.Abs(respawn.SpawnPoint.position.x - 33.5f) < 0.01f && health.Lives == 2, "First checkpoint contact");
                    Move(health, new Vector2(61, 0.9f)); Next(6); break;
                case 6:
                    if (elapsed < 0.25f) break;
                    var cps = UnityEngine.Object.FindObjectsByType<Checkpoint2D>().OrderBy(c => c.transform.position.x).ToArray();
                    Check(!cps[0].IsActive && cps[1].IsActive && health.Lives == 2, "Last checkpoint wins without healing");
                    Pass("Two actual checkpoint triggers, latest selected, no healing");
                    Move(health, new Vector2(63, -2)); Next(7); break;
                case 7:
                    if (elapsed < 0.3f) break;
                    Check(health.Lives == 1 && respawns == 1 && Vector2.Distance(health.transform.position, respawn.SpawnPoint.position) < 0.2f, "Fall and checkpoint respawn");
                    Check(session.Progress.Score == 100 && !collected.gameObject.activeSelf && healthEvents == 2, "Preserved score/cell and duplicate fall damage");
                    Check(hud.LivesText == "VIDAS  1 / 3", "Damage HUD");
                    Pass("Actual pit trigger loses exactly one life; latest checkpoint respawn; score and collected item preserved");
                    // Hazard still transports an invulnerable player without repeated damage.
                    Move(health, new Vector2(63, -2)); Next(8); break;
                case 8:
                    if (elapsed < 0.3f) break;
                    Check(health.Lives == 1 && respawns == 2, "Invulnerable fall returns safely");
                    Next(9); break;
                case 9:
                    if (elapsed < 1.5f) break;
                    Move(health, new Vector2(63, -2)); Next(10); break;
                case 10:
                    if (elapsed < 0.25f) break;
                    Check(health.Lives == 0 && session.IsGameOver && Time.timeScale == 0 && respawns == 2, "Lethal fall no respawn");
                    Check(!health.GetComponent<OrionController>().enabled && !health.GetComponent<OrionInput>().enabled && hud.GameOverVisible, "Game over blocks controls");
                    Check(!health.TakeDamage(99) && !session.Collect("blocked", 100) && health.Lives == 0 && session.Progress.Score == 100, "No damage or collection after death");
                    Pass("Invulnerable fall safe; lethal fall no respawn; zero clamp; Game Over; pause; controls and collections blocked");
                    var button = hud.GetComponentInChildren<Button>(true);
                    button.onClick.Invoke(); Next(11); break;
                case 11:
                    if (elapsed < 0.7f) break;
                    Check(health.Lives == 3 && !session.IsGameOver && session.Progress.Score == 0 && session.Progress.Collected == 0 && Time.timeScale == 1, "Restart data");
                    Check(UnityEngine.Object.FindObjectsByType<EnergyCell>().Length == 10 && UnityEngine.Object.FindObjectsByType<Checkpoint2D>().All(c => !c.IsActive), "Restart collectibles/checkpoints");
                    Check(health.GetComponent<OrionController>().enabled && health.GetComponent<OrionInput>().enabled && !hud.GameOverVisible && respawn.SpawnPoint.name == "Initial Safe Spawn", "Restart controls/HUD/spawn");
                    Pass("Retry button reloads scene; 3 lives; 0 points/items; 10 restored cells; checkpoints, HUD, controls and time reset");
                    Move(health, new Vector2(19, -2)); Next(12); break;
                case 12:
                    if (elapsed < 0.3f) break;
                    Check(health.Lives == 2 && Vector2.Distance(health.transform.position, respawn.SpawnPoint.position) < 0.2f && respawn.SpawnPoint.name == "Initial Safe Spawn", "Fallback initial spawn");
                    Pass("Without checkpoint, fall returns to initial safe spawn");
                    Finish(null); break;
            }
        }
        catch (Exception error) { Finish(error.ToString()); }
    }
    private static void Finish(string error)
    {
        File.WriteAllText("Logs/Stage04PlayValidation.txt", report + (error == null ? "RESULT: PASS\n" : "RESULT: FAIL\n" + error));
        if (error == null) Debug.Log("Stage 04 Play validation PASS."); else Debug.LogError(error);
        EditorApplication.ExitPlaymode();
    }
}
