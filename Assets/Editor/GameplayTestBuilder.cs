using System;
using System.IO;
using LostInSpace.Collectibles;
using LostInSpace.Environment;
using LostInSpace.UI;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using LostInSpace.Core;
using LostInSpace.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

internal static class GameplayTestBuilder
{
    public const string ScenePath = "Assets/Scenes/GameplayTest.unity";
    private const string RequestPath = "Library/LostInSpace.Stage04.request";

    [InitializeOnLoadMethod]
    private static void CheckRequest()
    {
        EditorApplication.delayCall += () =>
        {
            if (!File.Exists(RequestPath) || EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete(RequestPath);
            Generate();
            string before = Convert.ToBase64String(File.ReadAllBytes(ScenePath));
            Generate();
            if (before != Convert.ToBase64String(File.ReadAllBytes(ScenePath)))
                throw new InvalidOperationException("Repeated generation modified the existing scene.");
            GameplayTestValidation.Run();
        };
    }

    [MenuItem("Tools/Lost in Space/Create Missing Gameplay Test Scene")]
    public static void Generate()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (File.Exists(ScenePath))
        {
            RegisterBuildScene();
            Debug.Log("GameplayTest exists; preserved without modifications.");
            return;
        }
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Player/Orion.prefab");
        var tile = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Environments/TestBlock.png");
        int ground = LayerMask.NameToLayer("Ground");
        if (prefab == null || tile == null || ground < 0 || LayerMask.NameToLayer("Ladder") < 0)
            throw new InvalidOperationException("Stage 02 assets/layers must exist before generating CameraTest.");
        Scene previous = SceneManager.GetActiveScene();
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        try
        {
            SceneManager.SetActiveScene(scene);
            var spawn = new GameObject("Initial Safe Spawn").transform;
            spawn.position = new Vector3(2, 0.9f, 0);
            var actor = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            actor.transform.position = spawn.position;
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(2, 1.9f, -10);
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5;
            camera.backgroundColor = new Color(0.025f, 0.045f, 0.09f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            cameraObject.AddComponent<UniversalAdditionalCameraData>();
            var follow = cameraObject.AddComponent<CameraFollow2D>();
            var cameraSettings = new SerializedObject(follow);
            cameraSettings.FindProperty("target").objectReferenceValue = actor.transform;
            cameraSettings.FindProperty("minimum").vector2Value = new Vector2(-6, -7);
            cameraSettings.FindProperty("maximum").vector2Value = new Vector2(90, 20);
            cameraSettings.ApplyModifiedPropertiesWithoutUndo();
            follow.SnapToTarget();
            var respawn = actor.AddComponent<OrionRespawn>();
            var respawnSettings = new SerializedObject(respawn);
            respawnSettings.FindProperty("spawnPoint").objectReferenceValue = spawn;
            respawnSettings.FindProperty("followCamera").objectReferenceValue = follow;
            respawnSettings.FindProperty("groundLayers").intValue = 1 << ground;
            respawnSettings.ApplyModifiedPropertiesWithoutUndo();
            var light = new GameObject("Global Light 2D").AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Global;
            light.intensity = 1;

            Ground("Runway 0-18", 9, -0.5f, 18, 1);
            Ground("Runway 20-38", 29, -0.5f, 18, 1);
            Ground("Runway 40-62", 51, -0.5f, 22, 1);
            Ground("Runway 64-84", 74, -0.5f, 20, 1);
            Ground("Left Limit", -0.5f, 5, 1, 12);
            Ground("Right Limit", 84.5f, 5, 1, 12);
            Ground("Step 1", 25, 1.2f, 2.4f, 0.4f);
            Ground("Step 2", 27.5f, 2.4f, 2.4f, 0.4f);
            Ground("Step 3", 30, 3.6f, 2.4f, 0.4f);
            Ground("Step 4", 32.5f, 4.8f, 2.4f, 0.4f);
            Ladder(44, 0.1f, 7.5f);
            Ground("Ladder Landing A", 46.5f, 6, 2.4f, 0.4f);
            Ground("Upper Step A", 49, 7.2f, 2.4f, 0.4f);
            Ground("Upper Step B", 51.5f, 8.4f, 2.4f, 0.4f);
            Ground("Upper Step C", 54, 9.6f, 2.4f, 0.4f);
            Ladder(56.5f, 0.1f, 11.5f);
            Ground("Ladder Landing B", 59, 10, 2.4f, 0.4f);
            foreach (float x in new[] { 19f, 39f, 63f })
            {
                Zone("Pit Respawn", new Vector2(x, -4), new Vector2(2, 6));
                Visual("Pit Marker", new Vector2(x, -2), new Vector2(1.8f, 0.12f), new Color(1, 0.25f, 0.2f));
            }
            Zone("Fallback Below World", new Vector2(42, -9), new Vector2(100, 2));
            for (int i = 0; i <= 21; i++)
            {
                float x = i * 4;
                var marker = Visual("Distance Marker " + x + "m", new Vector2(x, 0.15f),
                    new Vector2(0.12f, 0.3f), Color.yellow);
                marker.GetComponent<SpriteRenderer>().sortingOrder = -1;
                var backdrop = Visual("Backdrop Column " + i, new Vector2(x, 7), new Vector2(0.12f, 14),
                    new Color(0.08f, 0.15f, 0.23f));
                backdrop.GetComponent<SpriteRenderer>().sortingOrder = -20;
            }
            for (int y = 2; y <= 16; y += 2)
            {
                var line = Visual("Height Guide " + y + "m", new Vector2(42, y), new Vector2(84, 0.04f),
                    new Color(0.07f, 0.12f, 0.2f));
                line.GetComponent<SpriteRenderer>().sortingOrder = -20;
            }
            AddGameplay(actor);
            EditorSceneManager.SaveScene(scene, ScenePath);
            RegisterBuildScene();
        }
        finally
        {
            if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
            EditorSceneManager.CloseScene(scene, true);
        }
        Debug.Log("Stage 04: GameplayTest generated; previous scenes and prefab preserved.");
    }

    private static GameObject Visual(string name, Vector2 position, Vector2 size, Color color)
    {
        var obj = new GameObject(name);
        obj.transform.position = position;
        obj.transform.localScale = new Vector3(size.x, size.y, 1);
        var renderer = obj.AddComponent<SpriteRenderer>();
        renderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Environments/TestBlock.png");
        renderer.color = color;
        return obj;
    }
    private static void Ground(string name, float x, float y, float width, float height)
    {
        var obj = Visual(name, new Vector2(x, y), new Vector2(width, height), new Color(0.25f, 0.55f, 0.65f));
        obj.layer = LayerMask.NameToLayer("Ground");
        obj.AddComponent<BoxCollider2D>();
    }
    private static void Ladder(float x, float bottom, float top)
    {
        var ladder = new GameObject("Ladder " + x);
        ladder.layer = LayerMask.NameToLayer("Ladder");
        ladder.transform.position = new Vector2(x, (bottom + top) * 0.5f);
        var box = ladder.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = new Vector2(1.1f, top - bottom);
        ladder.AddComponent<OrionLadder>();
        for (float y = bottom; y <= top; y += 0.4f)
            Visual("Rung", new Vector2(x, y), new Vector2(0.9f, 0.1f), new Color(1, 0.65f, 0.18f))
                .transform.SetParent(ladder.transform, true);
        foreach (float side in new[] { -0.45f, 0.45f })
            Visual("Rail", new Vector2(x + side, (bottom + top) * 0.5f), new Vector2(0.08f, top - bottom),
                new Color(1, 0.65f, 0.18f)).transform.SetParent(ladder.transform, true);
    }
    private static void Zone(string name, Vector2 position, Vector2 size)
    {
        var zone = new GameObject(name);
        zone.transform.position = position;
        var box = zone.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = size;
        zone.AddComponent<RespawnZone2D>();
    }
    internal static void Assign(UnityEngine.Object target, string field, UnityEngine.Object value)
    {
        var settings = new SerializedObject(target);
        settings.FindProperty(field).objectReferenceValue = value;
        settings.ApplyModifiedPropertiesWithoutUndo();
    }
    private static void RegisterBuildScene()
    {
        var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        var entry = scenes.Find(s => s.path == ScenePath);
        if (entry == null) scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
        else entry.enabled = true;
        EditorBuildSettings.scenes = scenes.ToArray();
        AssetDatabase.SaveAssets();
    }
    private static GameObject SaveNewPrefab(GameObject source, string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        var result = existing != null ? existing : PrefabUtility.SaveAsPrefabAsset(source, path);
        UnityEngine.Object.DestroyImmediate(source);
        return result;
    }
    private static void AddGameplay(GameObject actor)
    {
        var health = actor.AddComponent<OrionHealth>();
        var session = new GameObject("Gameplay Session").AddComponent<GameplaySession>();
        Assign(session, "player", health);
        var cellObject = Visual("Energy Cell", Vector2.zero, new Vector2(0.45f, 0.65f), Color.cyan);
        cellObject.AddComponent<BoxCollider2D>().isTrigger = true;
        cellObject.AddComponent<EnergyCell>();
        var cellPrefab = SaveNewPrefab(cellObject, "Assets/Prefabs/Collectibles/EnergyCell.prefab");
        Vector2[] positions = { new Vector2(5, 1), new Vector2(12, 1), new Vector2(22, 1),
            new Vector2(27.5f, 3.5f), new Vector2(32.5f, 5.9f), new Vector2(42, 1),
            new Vector2(46.5f, 7.1f), new Vector2(59, 11.1f), new Vector2(68, 1), new Vector2(80, 1) };
        for (int i = 0; i < positions.Length; i++)
        {
            var cell = (GameObject)PrefabUtility.InstantiatePrefab(cellPrefab);
            cell.name = "Energy Cell " + (i + 1).ToString("D2");
            cell.transform.position = positions[i];
            var component = cell.GetComponent<EnergyCell>();
            Assign(component, "session", session);
            var data = new SerializedObject(component);
            data.FindProperty("persistentId").stringValue = "GameplayTest/cell-" + (i + 1);
            data.ApplyModifiedPropertiesWithoutUndo();
        }
        var checkpointObject = Visual("Checkpoint", Vector2.zero, Vector2.one, new Color(1, 0.65f, 0.15f));
        checkpointObject.GetComponent<SpriteRenderer>().drawMode = SpriteDrawMode.Simple;
        checkpointObject.transform.localScale = new Vector3(0.3f, 1.6f, 1);
        checkpointObject.AddComponent<BoxCollider2D>().isTrigger = true;
        var checkpoint = checkpointObject.AddComponent<Checkpoint2D>();
        var safe = new GameObject("Safe Respawn").transform;
        safe.SetParent(checkpointObject.transform, false);
        safe.localPosition = new Vector3(-5, 0.0625f, 0);
        Assign(checkpoint, "safeSpawn", safe);
        var checkpointPrefab = SaveNewPrefab(checkpointObject, "Assets/Prefabs/Environment/Checkpoint.prefab");
        foreach (float x in new[] { 35f, 61f })
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(checkpointPrefab);
            instance.name = "Checkpoint " + x;
            instance.transform.position = new Vector3(x, 0.8f, 0);
            Assign(instance.GetComponent<Checkpoint2D>(), "session", session);
        }
        var spikes = new GameObject("Spikes");
        var damageBox = spikes.AddComponent<BoxCollider2D>();
        damageBox.size = new Vector2(1.4f, 0.45f);
        damageBox.offset = new Vector2(0, 0.225f);
        damageBox.isTrigger = true;
        spikes.AddComponent<ContactDamage2D>();
        // Original geometric placeholder, no external assets.
        for (int i = -1; i <= 1; i++)
        {
            var tooth = Visual("Spike tooth", new Vector2(i * 0.45f, 0.15f), new Vector2(0.34f, 0.34f), new Color(1, 0.25f, 0.25f));
            tooth.transform.rotation = Quaternion.Euler(0, 0, 45);
            tooth.transform.SetParent(spikes.transform, true);
        }
        var spikePrefab = SaveNewPrefab(spikes, "Assets/Prefabs/Environment/Spikes.prefab");
        foreach (float x in new[] { 9f, 24f, 48f, 73f })
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(spikePrefab);
            instance.transform.position = new Vector3(x, 0, 0);
        }
        var hudPrefab = SaveNewPrefab(CreateHUD(), "Assets/Prefabs/UI/GameplayHUD.prefab");
        var hud = (GameObject)PrefabUtility.InstantiatePrefab(hudPrefab);
        Assign(hud.GetComponent<GameplayHUD>(), "session", session);
        new GameObject("Event System", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }
    private static RectTransform Rect(string name, Transform parent, Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = min; rect.anchorMax = max;
        rect.offsetMin = offsetMin; rect.offsetMax = offsetMax;
        return rect;
    }
    private static Text Label(string name, Transform parent, string text, Vector2 min, Vector2 max, int fontSize)
    {
        var rect = Rect(name, parent, min, max, Vector2.zero, Vector2.zero);
        var label = rect.gameObject.AddComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.text = text; label.fontSize = fontSize; label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white; label.raycastTarget = false;
        return label;
    }
    private static GameObject CreateHUD()
    {
        var root = new GameObject("Gameplay HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        var hud = root.AddComponent<GameplayHUD>();
        var bar = Rect("Status Bar", root.transform, new Vector2(0, 1), Vector2.one, new Vector2(0, -100), Vector2.zero);
        bar.gameObject.AddComponent<Image>().color = new Color(0.02f, 0.04f, 0.08f, 0.94f);
        Assign(hud, "livesLabel", Label("Lives", bar, "VIDAS  3 / 3", Vector2.zero, new Vector2(0.3f, 1), 36));
        Assign(hud, "scoreLabel", Label("Score", bar, "PONTOS  0000", new Vector2(0.3f, 0), new Vector2(0.65f, 1), 36));
        Assign(hud, "cellsLabel", Label("Cells", bar, "CÉLULAS  0 / 10", new Vector2(0.65f, 0), Vector2.one, 36));
        var help = Rect("Controls", root.transform, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 60));
        help.gameObject.AddComponent<Image>().color = new Color(0.02f, 0.04f, 0.08f, 0.9f);
        Label("Controls Text", help, "A/D ou setas: mover     Shift: correr     Espaço: pular     W/S: escalar", Vector2.zero, Vector2.one, 26);
        var panel = Rect("Game Over", root.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        panel.gameObject.AddComponent<Image>().color = new Color(0.015f, 0.025f, 0.055f, 0.96f);
        Assign(hud, "gameOverPanel", panel.gameObject);
        Assign(hud, "finalScoreLabel", Label("Final Score", panel, "GAME OVER", new Vector2(0.1f, 0.5f), new Vector2(0.9f, 0.8f), 60));
        var retry = Rect("Retry", panel, new Vector2(0.32f, 0.28f), new Vector2(0.68f, 0.4f), Vector2.zero, Vector2.zero);
        retry.gameObject.AddComponent<Image>().color = new Color(0.1f, 0.45f, 0.6f);
        var button = retry.gameObject.AddComponent<Button>();
        Assign(hud, "retryButton", button);
        Label("Retry Label", retry, "Tentar novamente", Vector2.zero, Vector2.one, 40);
        panel.gameObject.SetActive(false);
        return root;
    }

}
