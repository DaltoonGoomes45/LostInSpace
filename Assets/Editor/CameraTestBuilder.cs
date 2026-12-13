using System;
using System.IO;
using LostInSpace.Core;
using LostInSpace.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

internal static class CameraTestBuilder
{
    public const string ScenePath = "Assets/Scenes/CameraTest.unity";
    private const string RequestPath = "Library/LostInSpace.Stage03.request";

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
            CameraTestValidation.Run();
        };
    }

    [MenuItem("Tools/Lost in Space/Create Missing Camera Test Scene")]
    public static void Generate()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (File.Exists(ScenePath))
        {
            Debug.Log("CameraTest exists; preserved without modifications.");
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
            EditorSceneManager.SaveScene(scene, ScenePath);
        }
        finally
        {
            if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
            EditorSceneManager.CloseScene(scene, true);
        }
        Debug.Log("Stage 03: CameraTest generated; previous scenes and prefab preserved.");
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
}
