using System;
using System.IO;
using LostInSpace.Enemies;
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

internal static class EnemyTestBuilder
{
    public const string ScenePath = "Assets/Scenes/EnemyTest.unity";
    private const string RequestPath = "Library/LostInSpace.Stage05.request";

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
            EnemyTestValidation.Run();
        };
    }

    [MenuItem("Tools/Lost in Space/Create Missing Enemy Test Scene")]
    public static void Generate()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (File.Exists(ScenePath))
        {
            RegisterBuildScene();
            Debug.Log("EnemyTest exists; preserved without modifications.");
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
            cameraSettings.FindProperty("maximum").vector2Value = new Vector2(136, 16);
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

            Ground("Sector 1 Slimes A", 9, -0.5f, 18, 1);
            Ground("Sector 1 Slimes B", 25, -0.5f, 10, 1);
            Ground("Sector 2 Drones", 44, -0.5f, 24, 1);
            Ground("Sector 3 Sentries", 71, -0.5f, 26, 1);
            Ground("Sector 4 Lasers", 96, -0.5f, 20, 1);
            Ground("Sector 5 Landing", 122, -0.5f, 16, 1);
            Ground("Left Limit", -0.5f, 5, 1, 12);
            Ground("Right Limit", 130.5f, 5, 1, 12);
            Ground("Slime Wall Ledge", 11.5f, 1.8f, 7, 0.4f);
            Ground("Slime Wall", 8, 2.7f, 0.4f, 1.4f);
            Ground("Slime Edge Ledge", 25, 1.2f, 6, 0.4f);
            Ground("Sentry Cover A", 65, 0.65f, 0.6f, 1.3f);
            Ground("Sentry Cover B", 77, 0.65f, 0.6f, 1.3f);
            Ground("Lift Landing", 123.5f, 4.8f, 3, 0.4f);
            Ladder(126, 0.1f, 6.5f);
            foreach (float x in new[] { 19f, 31f, 57f, 85f })
                Zone("Pit Respawn", new Vector2(x, -4), new Vector2(2, 6));
            Zone("Moving Platform Pit", new Vector2(110, -4), new Vector2(8, 6));
            Zone("Fallback Below World", new Vector2(65, -9), new Vector2(150, 2));
            for (int i = 0; i <= 32; i++)
            {
                float x = i * 4;
                var backdrop = Visual("Backdrop Column " + i, new Vector2(x, 6), new Vector2(0.08f, 12), new Color(0.08f, 0.15f, 0.23f));
                backdrop.GetComponent<SpriteRenderer>().sortingOrder = -20;
            }
            SectorLabel("01  SLIMES", 10);
            SectorLabel("02  DRONES", 44);
            SectorLabel("03  SENTINELAS", 71);
            SectorLabel("04  LASERS", 96);
            SectorLabel("05  PLATAFORMAS", 119);
            AddGameplay(actor);
            AddEnemies(actor, follow);
            EditorSceneManager.SaveScene(scene, ScenePath);
            RegisterBuildScene();
        }
        finally
        {
            if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
            EditorSceneManager.CloseScene(scene, true);
        }
        Debug.Log("Stage 05: EnemyTest generated; previous scenes and prefab preserved.");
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
        Vector2[] positions = { new Vector2(5, 1), new Vector2(15, 3), new Vector2(28, 2.4f),
            new Vector2(35, 1), new Vector2(50, 1), new Vector2(62, 1), new Vector2(75, 1),
            new Vector2(95, 1), new Vector2(116, 1), new Vector2(123.5f, 6) };
        for (int i = 0; i < positions.Length; i++)
        {
            var cell = (GameObject)PrefabUtility.InstantiatePrefab(cellPrefab);
            cell.name = "Energy Cell " + (i + 1).ToString("D2");
            cell.transform.position = positions[i];
            var component = cell.GetComponent<EnergyCell>();
            Assign(component, "session", session);
            var data = new SerializedObject(component);
            data.FindProperty("persistentId").stringValue = "EnemyTest/cell-" + (i + 1);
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
        foreach (float x in new[] { 55f, 104f })
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(checkpointPrefab);
            instance.name = "Checkpoint " + x;
            instance.transform.position = new Vector3(x, 0.8f, 0);
            Assign(instance.GetComponent<Checkpoint2D>(), "session", session);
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
        Assign(hud, "cellsLabel", Label("Cells", bar, "CÃƒâ€°LULAS  0 / 10", new Vector2(0.65f, 0), Vector2.one, 36));
        var help = Rect("Controls", root.transform, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 60));
        help.gameObject.AddComponent<Image>().color = new Color(0.02f, 0.04f, 0.08f, 0.9f);
        Label("Controls Text", help, "A/D ou setas: mover     Shift: correr     EspaÃƒÂ§o: pular     W/S: escalar", Vector2.zero, Vector2.one, 26);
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

    private static void SectorLabel(string text, float x)
    {
        var label = new GameObject(text).AddComponent<TextMesh>();
        label.transform.position = new Vector3(x, 4, 0);
        label.text = text; label.characterSize = 0.16f; label.fontSize = 40;
        label.anchor = TextAnchor.MiddleCenter; label.color = new Color(0.6f, 0.85f, 1);
    }
    private static Sprite OriginalSprite(string name, bool environment = false)
    {
        string path = "Assets/Sprites/" + (environment ? "Environments/" : "Enemies/") + name + ".png";
        var existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (existing != null) return existing;
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var texture = new Texture2D(32, 32, TextureFormat.RGBA32, false);
        for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++)
        {
            Color color = Color.clear;
            if (name == "SlimePlaceholder")
            {
                if (y >= 3 && ((x - 15f) * (x - 15f) / 225 + (y - 8f) * (y - 8f) / 400 <= 1)) color = new Color(0.3f, 0.9f, 0.4f);
                if (x >= 19 && x <= 24 && y >= 15 && y <= 21) color = Color.white;
                if (x >= 23 && x <= 24 && y >= 16 && y <= 19) color = new Color(0.05f, 0.1f, 0.15f);
            }
            else if (name == "DronePlaceholder")
            {
                if (Mathf.Abs(x - 15) + Mathf.Abs(y - 15) < 18 || (y > 10 && y < 21 && (x < 5 || x > 26))) color = new Color(0.65f, 0.35f, 0.95f);
                if (x >= 18 && x < 27 && y > 13 && y < 19) color = Color.cyan;
            }
            else if (name == "SentryPlaceholder")
            {
                if (x > 8 && x < 29 && y > 1 && y < 29) color = new Color(0.65f, 0.7f, 0.8f);
                if (x > 0 && x < 17 && y > 12 && y < 20) color = new Color(0.95f, 0.7f, 0.15f);
                if (x > 18 && x < 25 && y > 20 && y < 25) color = Color.cyan;
            }
            else if (name == "EnergyBolt")
            {
                if ((x - 15f) * (x - 15f) / 225 + (y - 15f) * (y - 15f) / 100 < 1) color = Color.cyan;
                if (x > 9 && x < 23 && y > 12 && y < 19) color = Color.white;
            }
            else if (name == "LaserBeam") color = x < 5 || x > 26 ? new Color(0.7f, 0.9f, 1) : Color.white;
            else
            {
                color = y > 24 ? new Color(1, 0.8f, 0.2f) : new Color(0.25f, 0.35f, 0.5f);
                if (y < 10 && (x + y) % 12 < 6) color = new Color(0.9f, 0.55f, 0.1f);
            }
            texture.SetPixel(x, y, color);
        }
        texture.Apply(); File.WriteAllBytes(path, texture.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite; importer.spritePixelsPerUnit = 32;
        importer.filterMode = FilterMode.Point; importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
    private static Rigidbody2D Kinematic(GameObject obj)
    {
        var body = obj.AddComponent<Rigidbody2D>(); body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0; body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        return body;
    }
    private static GameObject Actor(string name, string sprite, Vector2 scale, bool environment = false)
    {
        var obj = Visual(name, Vector2.zero, scale, Color.white);
        obj.GetComponent<SpriteRenderer>().sprite = OriginalSprite(sprite, environment);
        return obj;
    }
    internal static void Number(UnityEngine.Object target, string field, float value)
    {
        var data = new SerializedObject(target); data.FindProperty(field).floatValue = value; data.ApplyModifiedPropertiesWithoutUndo();
    }
    internal static void Mask(UnityEngine.Object target, string field, int value)
    {
        var data = new SerializedObject(target); data.FindProperty(field).intValue = value; data.ApplyModifiedPropertiesWithoutUndo();
    }
    internal static void Vector(UnityEngine.Object target, string field, Vector2 value)
    {
        var data = new SerializedObject(target); data.FindProperty(field).vector2Value = value; data.ApplyModifiedPropertiesWithoutUndo();
    }
    private static void ConfigurePath(WaypointMotion2D motion, Vector2 end, float speed, float wait)
    {
        var data = new SerializedObject(motion); var points = data.FindProperty("points"); points.arraySize = 2;
        points.GetArrayElementAtIndex(0).vector2Value = Vector2.zero; points.GetArrayElementAtIndex(1).vector2Value = end;
        data.ApplyModifiedPropertiesWithoutUndo(); Number(motion, "speed", speed); Number(motion, "endpointWait", wait);
    }
    private static GameObject Instance(GameObject prefab, string name, Vector2 position)
    {
        var obj = (GameObject)PrefabUtility.InstantiatePrefab(prefab); obj.name = name; obj.transform.position = position; return obj;
    }
    private static void AddEnemies(GameObject actor, CameraFollow2D follow)
    {
        GameplaySession session = null;
        // Resolve from this scene, not from any other open scene.
        foreach (var root in actor.scene.GetRootGameObjects()) if (root.TryGetComponent<GameplaySession>(out var candidate)) session = candidate;
        int ground = LayerMask.NameToLayer("Ground");
        var slime = Actor("Slime", "SlimePlaceholder", new Vector2(1.2f, 0.8f));
        Kinematic(slime); slime.AddComponent<BoxCollider2D>().isTrigger = true;
        slime.GetComponent<BoxCollider2D>().size = new Vector2(0.9f, 0.8f);
        slime.AddComponent<ContactDamage2D>(); slime.AddComponent<RespawnHazard2D>();
        Mask(slime.AddComponent<SlimePatrol2D>(), "groundLayers", 1 << ground);
        var slimePrefab = SaveNewPrefab(slime, "Assets/Prefabs/Enemies/Slime.prefab");
        Instance(slimePrefab, "Slime Wall Patrol", new Vector2(10, 2.35f));
        Instance(slimePrefab, "Slime Edge Patrol", new Vector2(24, 1.75f));
        var drone = Actor("Drone", "DronePlaceholder", new Vector2(1.2f, 0.8f));
        Kinematic(drone); drone.AddComponent<BoxCollider2D>().isTrigger = true;
        drone.AddComponent<ContactDamage2D>(); drone.AddComponent<RespawnHazard2D>();
        ConfigurePath(drone.AddComponent<WaypointMotion2D>(), new Vector2(5, 0), 3, 0);
        drone.AddComponent<DronePatrol2D>();
        var dronePrefab = SaveNewPrefab(drone, "Assets/Prefabs/Enemies/Drone.prefab");
        Instance(dronePrefab, "Drone Horizontal", new Vector2(36, 2));
        var diagonal = Instance(dronePrefab, "Drone Diagonal", new Vector2(45, 1.5f));
        ConfigurePath(diagonal.GetComponent<WaypointMotion2D>(), new Vector2(5, 2), 3, 0);
        var bolt = Actor("Energy Projectile", "EnergyBolt", new Vector2(0.5f, 0.22f));
        Kinematic(bolt); bolt.AddComponent<BoxCollider2D>().isTrigger = true; bolt.AddComponent<RespawnHazard2D>();
        var projectile = bolt.AddComponent<EnergyProjectile2D>();
        Mask(projectile, "obstacleLayers", 1 << ground); Mask(projectile, "playerLayers", 1 << LayerMask.NameToLayer("Player"));
        var boltPrefab = SaveNewPrefab(bolt, "Assets/Prefabs/Enemies/EnergyProjectile.prefab");
        var sentry = Actor("Sentry", "SentryPlaceholder", new Vector2(1.2f, 1.4f));
        sentry.layer = ground; sentry.AddComponent<BoxCollider2D>(); sentry.AddComponent<RespawnHazard2D>();
        Assign(sentry.AddComponent<Sentry2D>(), "projectilePrefab", boltPrefab.GetComponent<EnergyProjectile2D>());
        var sentryPrefab = SaveNewPrefab(sentry, "Assets/Prefabs/Enemies/Sentry.prefab");
        foreach (float x in new[] { 71f, 81f })
        {
            var instance = Instance(sentryPrefab, "Sentry " + x, new Vector2(x, 0.7f)).GetComponent<Sentry2D>();
            Assign(instance, "session", session); Assign(instance, "relevanceCamera", follow.GetComponent<Camera>());
        }
        var laser = Actor("Laser Barrier", "LaserBeam", new Vector2(0.25f, 3), true);
        laser.AddComponent<BoxCollider2D>().isTrigger = true; laser.AddComponent<ContactDamage2D>();
        laser.AddComponent<RespawnHazard2D>(); laser.AddComponent<TimedLaser2D>();
        var laserPrefab = SaveNewPrefab(laser, "Assets/Prefabs/Environment/LaserBarrier.prefab");
        Instance(laserPrefab, "Laser Vertical", new Vector2(90, 1.5f));
        var horizontal = Instance(laserPrefab, "Laser Horizontal", new Vector2(99, 0.35f));
        horizontal.transform.rotation = Quaternion.Euler(0, 0, 90);
        var platform = Actor("Moving Platform", "MovingPlatform", new Vector2(3, 0.4f), true);
        platform.layer = ground; Kinematic(platform); platform.AddComponent<BoxCollider2D>();
        ConfigurePath(platform.AddComponent<WaypointMotion2D>(), new Vector2(6, 0), 2, 0.5f);
        platform.AddComponent<MovingPlatform2D>();
        var platformPrefab = SaveNewPrefab(platform, "Assets/Prefabs/Environment/MovingPlatform.prefab");
        Instance(platformPrefab, "Platform Horizontal", new Vector2(107, 0));
        var lift = Instance(platformPrefab, "Platform Vertical", new Vector2(119, 0.3f));
        ConfigurePath(lift.GetComponent<WaypointMotion2D>(), new Vector2(0, 5), 2, 0.5f);
    }

}
