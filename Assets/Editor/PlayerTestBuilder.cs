using System;
using System.IO;
using LostInSpace.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

internal static class PlayerTestBuilder
{
    private const string PrefabPath = "Assets/Prefabs/Player/Orion.prefab";
    private const string ScenePath = "Assets/Scenes/PlayerTest.unity";
    private const string SpritePath = "Assets/Sprites/Characters/OrionPlaceholder.png";
    private const string TilePath = "Assets/Sprites/Environments/TestBlock.png";
    private const string RequestPath = "Library/LostInSpace.Stage02.request";

    [InitializeOnLoadMethod]
    private static void CheckRequest()
    {
        // A local, explicit one-shot request; ordinary project opens do nothing.
        EditorApplication.delayCall += () =>
        {
            if (!File.Exists(RequestPath) || EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete(RequestPath);
            Generate();
        };
    }

    [MenuItem("Tools/Lost in Space/Create Missing Player Test Assets")]
    public static void Generate()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        Directory.CreateDirectory("Assets/Prefabs/Player");
        Directory.CreateDirectory("Assets/Sprites/Characters");
        Directory.CreateDirectory("Assets/Sprites/Environments");
        int ground = EnsureLayer("Ground");
        int player = EnsureLayer("Player");
        int ladder = EnsureLayer("Ladder");
        if (Physics2D.GetIgnoreLayerCollision(player, ground) || Physics2D.GetIgnoreLayerCollision(player, ladder))
            throw new InvalidOperationException("Player collision matrix excludes Ground or Ladder. Review before generating.");
        Sprite orionSprite = EnsureSprite(SpritePath, true);
        Sprite tile = EnsureSprite(TilePath, false);
        const string materialPath = "Assets/Materials/OrionPhysics.physicsMaterial2D";
        var material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(materialPath);
        if (!File.Exists(materialPath))
        {
            material = new PhysicsMaterial2D("OrionPhysics") { friction = 0, bounciness = 0 };
            AssetDatabase.CreateAsset(material, materialPath);
        }
        if (!File.Exists(PrefabPath))
        {
            var actor = new GameObject("Orion");
            try
            {
                actor.layer = player;
                actor.AddComponent<SpriteRenderer>().sprite = orionSprite;
                var body = actor.AddComponent<Rigidbody2D>();
                body.gravityScale = 3;
                body.constraints = RigidbodyConstraints2D.FreezeRotation;
                body.interpolation = RigidbodyInterpolation2D.Interpolate;
                body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                var collider = actor.AddComponent<CapsuleCollider2D>();
                collider.size = new Vector2(0.7f, 1.5f);
                collider.sharedMaterial = material;
                actor.AddComponent<OrionInput>();
                var controller = actor.AddComponent<OrionController>();
                var settings = new SerializedObject(controller);
                settings.FindProperty("groundMask").intValue = 1 << ground;
                settings.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(actor, PrefabPath);
            }
            finally { UnityEngine.Object.DestroyImmediate(actor); }
        }
        if (!File.Exists(ScenePath)) CreateScene(tile, ground, ladder);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Validate();
        Debug.Log("Stage 02: PlayerTest assets ready. Existing assets were preserved.");
    }

    private static int EnsureLayer(string name)
    {
        int existing = LayerMask.NameToLayer(name);
        if (existing >= 0) return existing;
        var tags = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var layers = tags.FindProperty("layers");
        for (int i = 8; i < 32; i++)
        {
            if (!string.IsNullOrEmpty(layers.GetArrayElementAtIndex(i).stringValue)) continue;
            layers.GetArrayElementAtIndex(i).stringValue = name;
            tags.ApplyModifiedPropertiesWithoutUndo();
            return i;
        }
        throw new InvalidOperationException("No available layer for " + name);
    }

    private static Sprite EnsureSprite(string path, bool astronaut)
    {
        if (File.Exists(path))
        {
            var existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (existing == null) throw new InvalidOperationException("Existing file is not a Sprite: " + path);
            return existing;
        }
        int width = astronaut ? 20 : 16;
        int height = astronaut ? 32 : 16;
        var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            Color color = astronaut ? Color.clear : Color.white;
            if (astronaut)
            {
                if (x >= 3 && x <= 16 && y >= 3 && y <= 29) color = new Color(0.88f, 0.94f, 1f);
                if (y < 8 && x >= 8 && x <= 11) color = Color.clear;
                if (x >= 6 && x <= 17 && y >= 20 && y <= 26) color = new Color(0.08f, 0.25f, 0.4f);
                if (x >= 14 && x <= 17 && y >= 23 && y <= 25) color = Color.cyan;
                if (x >= 7 && x <= 12 && y >= 12 && y <= 15) color = new Color(1f, 0.5f, 0.12f);
            }
            texture.SetPixel(x, y, color);
        }
        texture.Apply();
        File.WriteAllBytes(path, texture.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spritePixelsPerUnit = astronaut ? 20 : 16;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static void CreateScene(Sprite tile, int ground, int ladderLayer)
    {
        Scene previous = SceneManager.GetActiveScene();
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        try
        {
            SceneManager.SetActiveScene(scene);
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 8f;
            camera.backgroundColor = new Color(0.025f, 0.045f, 0.09f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.transform.position = new Vector3(0, 2, -10);
            cameraObject.AddComponent<UniversalAdditionalCameraData>();
            var light = new GameObject("Global Light 2D").AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Global;
            light.intensity = 1;
            Block("Floor Left", new Vector2(-8, -1), new Vector2(10, 1), tile, ground);
            Block("Floor Center", new Vector2(0, -1), new Vector2(4, 1), tile, ground);
            Block("Floor Right", new Vector2(8, -1), new Vector2(10, 1), tile, ground);
            Block("Pit Safety Floor", new Vector2(0, -4.5f), new Vector2(28, 1), tile, ground);
            Block("Left Boundary", new Vector2(-13.5f, 1), new Vector2(1, 10), tile, ground);
            Block("Right Boundary", new Vector2(13.5f, 1), new Vector2(1, 10), tile, ground);
            Block("Step Low", new Vector2(-6.5f, 0.4f), new Vector2(2, 0.35f), tile, ground);
            Block("Step High", new Vector2(-4.3f, 1.6f), new Vector2(1.6f, 0.35f), tile, ground);
            Block("Ladder Landing", new Vector2(4.4f, 3.2f), new Vector2(2.5f, 0.4f), tile, ground);
            Block("Upper Jump Platform", new Vector2(8.2f, 4.4f), new Vector2(2, 0.4f), tile, ground);
            var ladder = new GameObject("Ladder - W/S or arrows; exit sideways");
            ladder.layer = ladderLayer;
            ladder.transform.position = new Vector3(2.5f, 0, 0);
            var trigger = ladder.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(1.1f, 8.3f);
            ladder.AddComponent<OrionLadder>();
            for (int i = 0; i < 17; i++)
            {
                var rung = Block("Rung", new Vector2(2.5f, -3.8f + i * 0.48f), new Vector2(0.9f, 0.1f), tile, ladderLayer, false);
                rung.GetComponent<SpriteRenderer>().color = new Color(1, 0.65f, 0.18f);
                rung.transform.SetParent(ladder.transform, true);
            }
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            var actor = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            actor.transform.position = new Vector3(-10, 0.5f, 0);
            EditorSceneManager.SaveScene(scene, ScenePath);
        }
        finally
        {
            if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
            EditorSceneManager.CloseScene(scene, true);
        }
    }

    private static GameObject Block(string name, Vector2 position, Vector2 size, Sprite sprite, int layer, bool solid = true)
    {
        var block = new GameObject(name);
        block.layer = layer;
        block.transform.position = position;
        block.transform.localScale = new Vector3(size.x, size.y, 1);
        var renderer = block.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = new Color(0.25f, 0.55f, 0.65f);
        if (solid) block.AddComponent<BoxCollider2D>();
        return block;
    }

    [MenuItem("Tools/Lost in Space/Validate Player Test Assets")]
    public static void Validate()
    {
        var actor = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (actor == null || actor.GetComponent<OrionController>() == null || actor.GetComponent<OrionInput>() == null)
            throw new InvalidOperationException("Orion prefab is missing its controller/input.");
        if (actor.GetComponent<Rigidbody2D>().gravityScale != 3 || actor.GetComponent<Collider2D>().isTrigger)
            throw new InvalidOperationException("Orion physics configuration is invalid.");
        if (actor.GetComponent<SpriteRenderer>().sprite == null || !File.Exists(ScenePath))
            throw new InvalidOperationException("Sprite or PlayerTest scene missing.");
        var configuration = new SerializedObject(actor.GetComponent<OrionController>());
        if (configuration.FindProperty("groundMask").intValue != (1 << LayerMask.NameToLayer("Ground")))
            throw new InvalidOperationException("Orion ground mask does not match Ground.");
        Scene scene = SceneManager.GetSceneByPath(ScenePath);
        bool opened = !scene.IsValid() || !scene.isLoaded;
        if (opened) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        try
        {
            int actors = 0, ladders = 0, cameras = 0, lights = 0, platforms = 0;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                actors += root.GetComponentsInChildren<OrionController>(true).Length;
                foreach (var climbable in root.GetComponentsInChildren<OrionLadder>(true))
                {
                    if (!climbable.GetComponent<BoxCollider2D>().isTrigger)
                        throw new InvalidOperationException("Ladder collider is not a trigger.");
                    ladders++;
                }
                foreach (var camera in root.GetComponentsInChildren<Camera>(true))
                    if (camera.orthographic) cameras++;
                foreach (var light in root.GetComponentsInChildren<Light2D>(true))
                    if (light.lightType == Light2D.LightType.Global) lights++;
                foreach (var collider in root.GetComponentsInChildren<Collider2D>(true))
                    if (!collider.isTrigger && collider.gameObject.layer == LayerMask.NameToLayer("Ground")) platforms++;
            }
            if (actors != 1 || ladders != 1 || cameras != 1 || lights != 1 || platforms < 7)
                throw new InvalidOperationException("PlayerTest scene structure is incomplete or duplicated.");
        }
        finally { if (opened) EditorSceneManager.CloseScene(scene, true); }
        Directory.CreateDirectory("Logs");
        File.WriteAllText("Logs/Stage02Validation.txt", "Unity " + Application.unityVersion +
            "\nPrefab components, gravity, collider, sprite, Ground mask: PASS\n" +
            "Scene: one Orion, one trigger ladder, one orthographic camera, one global light and ground platforms: PASS\n" +
            "Gameplay: not executed by this structural validator.\n");
    }
}
