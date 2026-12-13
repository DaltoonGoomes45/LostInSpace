using System;
using System.IO;
using System.Linq;
using LostInSpace.Core;
using LostInSpace.Player;
using LostInSpace.Enemies;
using LostInSpace.Environment;
using LostInSpace.Collectibles;
using LostInSpace.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
internal static class SignalValidation
{
    private const string Prefix = "LostInSpace.Stage06.Play.";
    private static int phase;
    private static float phaseTime, started, offset, minimum, maximum;
    private static string report;
    private static Keyboard keyboard;
    private static Vector2 droneStart, diagonalStart;
    private static EnergyProjectile2D lifetimeBolt, collisionBolt;
    private static bool sawWarning;
    private static int shots;
    private static Vector2[] frozen;
    private static int[] frozenShots;
    private static int respawns;
    private static int livesBefore;
    [InitializeOnLoadMethod]
    private static void Init()
    {
        EditorApplication.playModeStateChanged += OnMode;
        EditorApplication.update += Tick;
        EditorApplication.delayCall += () =>
        {
            if (!File.Exists("Library/LostInSpace.Stage06.play-request") || EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete("Library/LostInSpace.Stage06.play-request"); Run();
        };
    }
    [MenuItem("Tools/Lost in Space/Run Visual Test Play Validation")]
    public static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (SceneManager.sceneCount != 1 || SceneManager.GetActiveScene().isDirty) { Debug.LogWarning("Save the current scene before validation."); return; }
        SessionState.SetString(Prefix + "previous", SceneManager.GetActiveScene().path);
        SessionState.SetBool(Prefix + "active", true);
        EditorSceneManager.OpenScene(SignalBuilder.ScenePath);
        EditorApplication.EnterPlaymode();
    }
    private static void OnMode(PlayModeStateChange mode)
    {
        if (!SessionState.GetBool(Prefix + "active", false)) return;
        if (mode == PlayModeStateChange.EnteredPlayMode)
        {
            started = Time.realtimeSinceStartup; report = "Stage 06 Play Mode integration\n";
            keyboard = InputSystem.AddDevice<Keyboard>("EnemyTestVirtualKeyboard");
            lifetimeBolt = collisionBolt = null; sawWarning = false; shots = respawns = 0; frozen = null; frozenShots = null;
            droneStart = Position("Drone Horizontal"); diagonalStart = Position("Drone Diagonal");
            Next(0);
        }
        if (mode == PlayModeStateChange.ExitingPlayMode && keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
        if (mode == PlayModeStateChange.EnteredEditMode)
        {
            SessionState.SetBool(Prefix + "active", false);
            var previous = SessionState.GetString(Prefix + "previous", "");
            if (!string.IsNullOrEmpty(previous)) EditorSceneManager.OpenScene(previous);
        }
    }
    private static Vector2 Position(string name) => GameObject.Find(name).GetComponent<Rigidbody2D>().position;
    private static void Next(int value) { phase = value; phaseTime = Time.realtimeSinceStartup; }
    private static void Pass(string text) { report += "PASS: " + text + "\n"; }
    private static void Check(bool value, string text) { EnemyTestValidation.Check(value, "Phase " + phase + ": " + text); }
    private static void Move(OrionHealth health, Vector2 position)
    {
        health.GetComponent<OrionController>().ResetMovementState();
        health.GetComponent<Rigidbody2D>().position = position; health.transform.position = position; Physics2D.SyncTransforms();
        UnityEngine.Object.FindAnyObjectByType<CameraFollow2D>().SnapToTarget();
    }
    private static EnergyProjectile2D Bolt(Vector2 position, Vector2 direction)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/EnergyProjectile.prefab");
        var bolt = UnityEngine.Object.Instantiate(prefab, position, Quaternion.identity).GetComponent<EnergyProjectile2D>();
        bolt.Launch(direction); return bolt;
    }
    private static void Tick()
    {
        if (!SessionState.GetBool(Prefix + "active", false) || !EditorApplication.isPlaying || EditorApplication.isPaused || keyboard == null) return;
        try
        {
            if (Time.realtimeSinceStartup - started > 100) throw new Exception("Timed out at phase " + phase);
            var session = UnityEngine.Object.FindAnyObjectByType<GameplaySession>(); if (session == null) return;
            var health = session.Player;
            var body = health.GetComponent<Rigidbody2D>();
            var movement = health.GetComponent<OrionController>();
            var respawn = health.GetComponent<OrionRespawn>();
            float elapsed = Time.realtimeSinceStartup - phaseTime;
            Key[] keys = Array.Empty<Key>();
            var sentries = UnityEngine.Object.FindObjectsByType<Sentry2D>().OrderBy(s => s.name).ToArray();
            var laser = GameObject.Find("Laser Vertical").GetComponent<TimedLaser2D>();
            switch (phase)
            {
                case 0:
                    if (elapsed < 0.5f) break;
                    Check(health.Lives == 3, "Three initial lives");
                    foreach(var anim in UnityEngine.Object.FindObjectsByType<Animator>())
                    {
                        Check(anim.isInitialized && !anim.applyRootMotion && anim.GetComponent<SpriteRenderer>().sprite, anim.name);
                        foreach(var clip in anim.runtimeAnimatorController.animationClips)
                        {
                            var binding=AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
                            Check(binding.propertyName=="m_Sprite","Only sprite curves");
                            foreach(var key in AnimationUtility.GetObjectReferenceCurve(clip,binding))
                                Check(key.value is Sprite sp && sp.texture && sp.texture.filterMode==FilterMode.Point && sp.pixelsPerUnit==32,"Valid sprite");
                        }
                    }
                    Check(health.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Idle"),"Idle state");
                    Pass("Sprite curves, textures, PPU, initialized controllers and Idle");
                    lifetimeBolt = Bolt(new Vector2(4, 10), Vector2.right);
                    Next(1); break;
                case 1:
                    if (elapsed < 7) break;
                    var slimes = UnityEngine.Object.FindObjectsByType<SlimePatrol2D>();
                    Check(slimes.Sum(s => s.WallTurns) > 0 && slimes.All(s => s.EdgeTurns > 0), "Slime wall and edge detection");
                    Check(slimes.All(s => s.transform.position.y > 1.5f), "Slimes stay on ledges");
                    Check(Vector2.Distance(Position("Drone Horizontal"), droneStart) > 0.2f && Mathf.Abs(Position("Drone Horizontal").y - droneStart.y) < 0.01f, "Horizontal drone patrol");
                    Check(Mathf.Abs(Position("Drone Diagonal").y - diagonalStart.y) > 0.1f, "Diagonal drone patrol");
                    Check(lifetimeBolt == null && sentries.All(s => s.ShotsFired == 0), "Lifetime removal; no offscreen shots");
                    Pass("Slime patrol, walls/edges, retained height; horizontal/diagonal drones; projectile lifetime; offscreen sentries idle");
                    Move(health, slimes[0].transform.position); Next(2); break;
                case 2:
                    if (elapsed < 0.15f) break;
                    Check(health.GetComponent<Animator>().GetInteger("Pose")==6,"Hurt");
                    Check(health.Lives == 2, "Slime contact damages once");
                    Move(health, Position("Drone Horizontal")); Next(3); break;
                case 3:
                    if (elapsed < 0.15f) break;
                    Check(health.Lives == 2 && health.IsInvulnerable, "Drone contact respects existing invulnerability");
                    Move(health, new Vector2(67, 0.9f));
                    collisionBolt = Bolt(new Vector2(66, 0.7f), Vector2.left);
                    sawWarning = false; Next(4); break;
                case 4:
                    sawWarning |= sentries[0].IsWarning && sentries[0].GetComponent<Animator>().GetInteger("Pose")==1;
                    if(sentries[0].GetComponent<Animator>().GetInteger("Pose")==2) shots++;
                    if (elapsed > 2.55f && body.position.x > 65) Move(health, new Vector2(63, .9f));
                    if (elapsed < 4.3f) break;
                    Check(shots>0 && sawWarning && sentries[0].ShotsFired >= 1 && sentries[0].LiveProjectiles == 0, "Sentry warning/fire; cover removes projectile");
                    Check(collisionBolt == null && health.Lives == 2, "Obstacle collision/removal and safe cover");
                    Check(sentries.All(s => s.LiveProjectiles <= 2), "Projectile cap");
                    Pass("Contact damage deduplication; sentry warning then shot; swept collision with cover; bounded projectile count");
                    // The second tower now has line of sight to the laser. Isolate laser damage.
                    foreach (var guard in sentries) guard.enabled = false;
                    Move(health, new Vector2(87, 0.9f)); Next(5); break;
                case 5:
                    if (laser.IsActive || laser.IsWarning) break;
                    Move(health, new Vector2(90, 0.9f)); livesBefore = health.Lives; Next(6); break;
                case 6:
                    if (elapsed < 0.1f) break;
                    Check(health.Lives == livesBefore && !laser.IsActive, "Inactive laser harmless");
                    sawWarning = false; Next(7); break;
                case 7:
                    sawWarning |= laser.IsWarning;
                    if (health.Lives == livesBefore) break;
                    Check(sawWarning && laser.IsActive && health.Lives == 1, "Laser warning, activation and exactly one damage");
                    Move(health, new Vector2(95, 0.9f));
                    Pass("Laser inactive harmless; warning; active damage through shared invulnerability"); Next(8); break;
                case 8:
                    if (elapsed < 1.6f) break;
                    foreach (var guard in sentries) guard.enabled = true;
                    Bolt(body.position + Vector2.left, Vector2.right);
                    Bolt(body.position + Vector2.left, Vector2.right);
                    Next(9); break;
                case 9:
                    if (elapsed < 0.4f) break;
                    Check(session.IsGameOver && health.Lives == 0 && Time.timeScale == 0, "Projectile impact triggers Game Over once");
                    frozen = UnityEngine.Object.FindObjectsByType<Rigidbody2D>().OrderBy(b => b.gameObject.name).Select(b => b.position).ToArray();
                    frozenShots = sentries.Select(s => s.ShotsFired).ToArray();
                    sawWarning = laser.IsActive; Next(10); break;
                case 10:
                    if (elapsed < 0.7f) break;
                    Check(frozen.SequenceEqual(UnityEngine.Object.FindObjectsByType<Rigidbody2D>().OrderBy(b => b.gameObject.name).Select(b => b.position)), "Physics frozen on Game Over");
                    Check(frozenShots.SequenceEqual(sentries.Select(s => s.ShotsFired)) && laser.IsActive == sawWarning, "Sentries and traps frozen");
                    Check(!session.Collect("after-death", 100), "Game Over blocks collection");
                    Pass("Projectile hits player once; Game Over freezes enemies, platforms, projectiles, sentries and lasers");
                    UnityEngine.Object.FindAnyObjectByType<GameplayHUD>().GetComponentInChildren<Button>(true).onClick.Invoke(); Next(11); break;
                case 11:
                    if (elapsed < 0.4f) break;
                    Check(health.Lives == 3 && Time.timeScale == 1 && !session.IsGameOver && sentries.All(s => s.ShotsFired == 0), "Restart restores run and sentries");
                    Check(UnityEngine.Object.FindObjectsByType<EnergyCell>().Length == 10 && UnityEngine.Object.FindObjectsByType<Checkpoint2D>().All(c => !c.IsActive), "Restart collectibles/checkpoints");
                    Pass("Retry restores enemy scene, lives, collectibles, checkpoints, sentries and time");
                    Move(health, Position("Platform Horizontal") + new Vector2(0, 1)); Next(12); break;
                case 12:
                    if (elapsed < 0.5f) break;
                    Check(movement.IsGrounded, "Board horizontal platform");
                    offset = body.position.x - Position("Platform Horizontal").x;
                    minimum = maximum = body.position.x; Next(13); break;
                case 13:
                    minimum = Mathf.Min(minimum, body.position.x); maximum = Mathf.Max(maximum, body.position.x);
                    Check(Mathf.Abs(body.position.x - Position("Platform Horizontal").x - offset) < 0.2f, "Horizontal rider drift");
                    Check(body.gravityScale == 3, "Platform does not change gravity");
                    if (elapsed < 6.5f) break;
                    Check(maximum - minimum > 4, "Horizontal travel and reversals");
                    Pass("Horizontal platform transports player through endpoints without parenting or gravity changes");
                    Move(health, Position("Platform Vertical") + new Vector2(0, 1)); Next(14); break;
                case 14:
                    if (elapsed < 0.6f) break;
                    Check(movement.IsGrounded, "Board vertical platform");
                    offset = body.position.y - Position("Platform Vertical").y;
                    minimum = maximum = body.position.y; Next(15); break;
                case 15:
                    minimum = Mathf.Min(minimum, body.position.y); maximum = Mathf.Max(maximum, body.position.y);
                    Check(Mathf.Abs(body.position.y - Position("Platform Vertical").y - offset) < 0.2f, "Vertical rider drift");
                    if (elapsed < 6.5f) break;
                    Check(maximum - minimum > 4 && body.gravityScale == 3, "Vertical travel and reversals");
                    Pass("Vertical platform transports player up/down through waits and reversals");
                    offset = body.position.x; Next(16); break;
                case 16:
                    keys = new[] { Key.D };
                    if (elapsed < 0.2f) break;
                    Check(body.position.x - offset > 0.5f, "Walking on platform");
                    offset = body.position.y; Next(17); break;
                case 17:
                    keys = new[] { Key.Space };
                    if (elapsed < 0.2f) break;
                    Check(health.GetComponent<Animator>().GetInteger("Pose")==3,"Jump pose");
                    Check(body.position.y > offset + 1 && !movement.IsGrounded, "Jump from platform");
                    Pass("Walking and jumping on moving platform");
                    keys = Array.Empty<Key>();
                    Move(health, new Vector2(5, 1)); Next(18); break;
                case 18:
                    if (elapsed < 0.2f) break;
                    Check(session.Progress.Score == 100, "Collect before respawn");
                    Move(health, new Vector2(104, 0.9f)); Next(19); break;
                case 19:
                    if (elapsed < 0.2f) break;
                    Check(respawn.SpawnPoint.name == "Safe Respawn", "Checkpoint activation");
                    respawn.Respawned += () => respawns++;
                    Move(health, new Vector2(110, -2)); Next(20); break;
                case 20:
                    if (elapsed < 0.3f) break;
                    Check(respawns == 1 && health.Lives == 2 && session.Progress.Score == 100 && session.Progress.Collected == 1, "Fall retains score and respawns safely");
                    Check(Vector2.Distance(body.position, respawn.SpawnPoint.position) < 0.2f && body.gravityScale == 3, "Safe static checkpoint, detached from carrier");
                    Pass("Safe checkpoint respawn after moving platforms; score retained; movement/gravity reset");
                    var sky=UnityEngine.Object.FindAnyObjectByType<SignalParallax>();
                    Check(sky.Sector==2 && sky.layers.All(l=>l.bounds.Contains(new Vector3(sky.view.transform.position.x,sky.view.transform.position.y,0))),"Parallax after respawn");
                    Pass("Hurt, Jump, sentry Charge/Fire and station parallax after respawn");
                    Move(health,new Vector2(126,.9f)); Next(21); break;
                case 21:
                    keys=new[]{Key.W};
                    if(elapsed<.6f) break;
                    Check(health.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Climb"),"Climb");
                    Move(health,new Vector2(2,.9f)); Next(22); break;
                case 22:
                    keys=new[]{Key.D};
                    if(elapsed<.4f) break;
                    Check(health.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Walk"),"Walk");
                    Next(23); break;
                case 23:
                    keys=new[]{Key.D,Key.LeftShift};
                    if(elapsed<.3f) break;
                    Check(health.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Run"),"Run");
                    Move(health,new Vector2(3,6)); Next(24); break;
                case 24:
                    if(elapsed<.25f) break;
                    Check(health.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Fall"),"Fall");
                    Pass("Climb, Walk, Run and Fall states");
                    Next(25); break;
                case 25:
                    for(int i=0;i<3;i++)
                    {
                        var bg=UnityEngine.Object.FindAnyObjectByType<SignalParallax>();
                        bg.view.aspect=new[]{.5625f,1.77778f,2.3333f}[i];
                        bg.SendMessage("LateUpdate");
                        Vector2 center=bg.view.transform.position;
                        Vector2 corner=new Vector2(bg.view.aspect,1)*bg.view.orthographicSize;
                        Check(bg.layers.All(l=>l.bounds.Contains(center+corner)&&l.bounds.Contains(center-corner)),"Viewport coverage");
                    }
                    Pass("Parallax bounds at portrait, standard and ultrawide aspects");
                    Finish(null); break;
            }
            if (keyboard != null && keyboard.added) InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
        }
        catch (Exception error) { Finish(error.ToString()); }
    }
    private static void Finish(string error)
    {
        File.WriteAllText("Logs/Stage06PlayValidation.txt", report + (error == null ? "RESULT: PASS\n" : "RESULT: FAIL\n" + error));
        if (error == null) Debug.Log("Stage 06 Play validation PASS."); else Debug.LogError(error);
        EditorApplication.ExitPlaymode();
    }
}
