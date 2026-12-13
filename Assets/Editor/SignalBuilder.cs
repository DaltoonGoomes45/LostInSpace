using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using LostInSpace.Player;
using LostInSpace.Core;
using LostInSpace.Environment;
using LostInSpace.Enemies;
using LostInSpace.Collectibles;
using Object = UnityEngine.Object;

internal static class SignalBuilder
{
    public const string ScenePath = "Assets/Scenes/VisualTest.unity";
    const string Request = "Library/Signal.request";
    [InitializeOnLoadMethod]
    static void Init() => EditorApplication.delayCall += () =>
    {
        if (!File.Exists(Request) || EditorApplication.isPlayingOrWillChangePlaymode) return;
        File.Delete(Request);
        Build();
        SignalValidation.Run();
    };
    static Sprite Art(string id)
    {
        string path = "Assets/Sprites/"+id+".png";
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        var cfg = new TextureImporterSettings();
        imp.ReadTextureSettings(cfg);
        if (imp.textureType != TextureImporterType.Sprite || imp.spriteImportMode != SpriteImportMode.Single ||
            imp.spritePixelsPerUnit != 32 || imp.filterMode != FilterMode.Point || imp.mipmapEnabled ||
            imp.textureCompression != TextureImporterCompression.Uncompressed || cfg.spriteMeshType != SpriteMeshType.FullRect)
        {
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = 32;
            imp.mipmapEnabled = false;
            imp.filterMode = FilterMode.Point;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.npotScale = TextureImporterNPOTScale.None;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.ReadTextureSettings(cfg);
            cfg.spriteMeshType = SpriteMeshType.FullRect;
            imp.SetTextureSettings(cfg);
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path) ?? throw new Exception(path);
    }
    static string Frames(string state) => (" Idle Walk Run Jump Fall Climb Hurt ".Contains(" "+state+" ") ? "Characters" :
        state=="Cell" ? "Collectibles" : " Beam Beacon Lift ".Contains(" "+state+" ") ? "Environments" : "Enemies")+"/Signal/"+state;
    static void Animate(GameObject go,string folder,params string[] names)
    {
        string root = "Assets/Animations/"+folder+"/Signal";
        string path = root+names[0]+".controller";
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
        if (!controller)
        {
            controller = AnimatorController.CreateAnimatorControllerAtPath(path);
            var sm = controller.layers[0].stateMachine;
            controller.AddParameter("Pose",AnimatorControllerParameterType.Int);
            for (int n=0;n<names.Length;n++)
            {
                string name = names[n];
                string file = root+name+".anim";
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(file);
                if (!clip)
                {
                    float fps = name=="Run" ? 14 : name=="Fire" ? 24 : name=="Idle" ? 4 : 8;
                    clip = new AnimationClip { frameRate = fps };
                    var keys = Enumerable.Range(0,5).Select(i=>new ObjectReferenceKeyframe {time=i/fps,value=Art(Frames(name)+(i%4))}).ToArray();
                    AnimationUtility.SetObjectReferenceCurve(clip,EditorCurveBinding.PPtrCurve("",typeof(SpriteRenderer),"m_Sprite"),keys);
                    var settings = AnimationUtility.GetAnimationClipSettings(clip);
                    settings.loopTime = true;
                    AnimationUtility.SetAnimationClipSettings(clip,settings);
                    AssetDatabase.CreateAsset(clip,file);
                }
                var state = sm.AddState(name,new Vector3(270,50+n*65,0));
                state.motion = clip;
                if (n==0) sm.defaultState = state;
                if (names.Length>1)
                {
                    var tr = sm.AddAnyStateTransition(state);
                    tr.hasExitTime = false;
                    tr.canTransitionToSelf = false;
                    tr.duration = 0;
                    tr.AddCondition(AnimatorConditionMode.Equals,n,"Pose");
                }
            }
        }
        var sr = go.GetComponent<SpriteRenderer>();
        sr.sprite = Art(Frames(names[0])+"0");
        sr.sortingOrder = folder=="Player" ? 10 : 4;
        PrefabUtility.RecordPrefabInstancePropertyModifications(sr);
        var animator = go.AddComponent<Animator>();
        animator.applyRootMotion = false;
        animator.runtimeAnimatorController = controller;
        if (names.Length>1) go.AddComponent<SignalPose>();
    }
    static SpriteRenderer Draw(string name, Sprite sprite, Vector2 pos,int order)
    {
        var sr = new GameObject(name).AddComponent<SpriteRenderer>();
        sr.sprite=sprite; sr.transform.position=pos; sr.sortingOrder=order;
        return sr;
    }
    static void Glow(Transform parent, Color color)
    {
        var lamp = new GameObject("Halo").AddComponent<Light2D>();
        lamp.transform.SetParent(parent,false);
        lamp.lightType = Light2D.LightType.Point;
        lamp.color=color; lamp.intensity=.65f; lamp.pointLightOuterRadius=1.8f;
    }
    [MenuItem("Tools/Lost in Space/Create Missing Visual Test")]
    public static void Build()
    {
        if (File.Exists(ScenePath) || EditorApplication.isPlayingOrWillChangePlaymode) return;
        foreach (var folder in new[]{"Player","Enemies","Environment"}) Directory.CreateDirectory("Assets/Animations/"+folder);
        AssetDatabase.Refresh();
        var old = SceneManager.GetActiveScene();
        string staging = AssetDatabase.GenerateUniqueAssetPath("Assets/Scenes/SignalWork.unity");
        if (!AssetDatabase.CopyAsset(EnemyTestBuilder.ScenePath,staging)) throw new Exception("Copy failed");
        var scene = EditorSceneManager.OpenScene(staging,OpenSceneMode.Additive);
        try
        {
            SceneManager.SetActiveScene(scene);
            var roots=scene.GetRootGameObjects();
            var view=roots.SelectMany(x=>x.GetComponents<Camera>()).Single();
            var para=new GameObject("Signal Skies").AddComponent<SignalParallax>();
            para.view=view;
            var zones=new[]{"Planet","Caves","Station"};
            para.backgrounds=zones.SelectMany(z=>new[]{Art("Backgrounds/"+z+0),Art("Backgrounds/"+z+1)}).ToArray();
            para.layers=Enumerable.Range(0,2).Select(i=>Draw("Sky "+i,para.backgrounds[i],view.transform.position,-50+i)).ToArray();
            foreach(var layer in para.layers)
            {
                layer.drawMode=SpriteDrawMode.Tiled;
                layer.size=new Vector2(48,12);
                layer.transform.position=new Vector3(3,2,0);
            }
            const string boltPath="Assets/Prefabs/Enemies/SignalBolt.prefab";
            if (!File.Exists(boltPath))
            {
                var src=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/EnergyProjectile.prefab"));
                Animate(src,"Enemies","Bolt");
                PrefabUtility.SaveAsPrefabAsset(src,boltPath);
                Object.DestroyImmediate(src);
            }
            foreach(var go in roots)
            {
                var sr=go.GetComponent<SpriteRenderer>();
                float x=go.transform.position.x;
                string biome="Environments/"+zones[x<32?0:x<86?1:2]+"/";
                if (go.GetComponent<OrionController>()) Animate(go,"Player","Idle","Walk","Run","Jump","Fall","Climb","Hurt");
                else if(go.GetComponent<SlimePatrol2D>()) Animate(go,"Enemies","Rest","Bounce");
                else if(go.GetComponent<DronePatrol2D>()) Animate(go,"Enemies","Hover","Patrol");
                else if(go.TryGetComponent<Sentry2D>(out var tower))
                {
                    Animate(go,"Enemies","Stand","Charge","Fire");
                    GameplayTestBuilder.Assign(tower,"projectilePrefab",AssetDatabase.LoadAssetAtPath<GameObject>(boltPath).GetComponent<EnergyProjectile2D>());
                }
                else if(go.TryGetComponent<EnergyCell>(out var cell))
                {
                    Animate(go,"Environment","Cell"); Glow(go.transform,Color.cyan);
                    var data=new SerializedObject(cell);
                    data.FindProperty("persistentId").stringValue=cell.PersistentId.Replace("EnemyTest","VisualTest");
                    data.ApplyModifiedPropertiesWithoutUndo();
                }
                else if(go.GetComponent<Checkpoint2D>()) { Animate(go,"Environment","Beacon"); Glow(go.transform,Color.green); }
                else if(go.GetComponent<TimedLaser2D>()) Animate(go,"Environment","Beam");
                else if(go.GetComponent<MovingPlatform2D>()) Animate(go,"Environment","Lift");
                else if(go.GetComponent<OrionLadder>())
                {
                    foreach(var part in go.GetComponentsInChildren<SpriteRenderer>()) part.enabled=false;
                    var rail=Draw("Rail",Art("Environments/Signal/Rail"),go.transform.position,-1);
                    rail.drawMode=SpriteDrawMode.Tiled; rail.size=go.GetComponent<BoxCollider2D>().size;
                }
                else if(sr && go.layer==LayerMask.NameToLayer("Ground"))
                {
                    sr.enabled=false;
                    var tile=Draw("Deck",Art(biome+"Deck"),go.transform.position,0);
                    tile.drawMode=SpriteDrawMode.Tiled;
                    tile.size=go.GetComponent<BoxCollider2D>().bounds.size;
                }
                else if(go.name.StartsWith("Backdrop") || go.GetComponent<TextMesh>()) go.SetActive(false);
            }
            Physics2D.SyncTransforms();
            foreach(int x in new[]{3,7,16,21,29,33,39,43,52,59,67,74,83,87,93,102,115,128})
            {
                var prop=Draw("Scenery",Art("Environments/"+zones[x<32?0:x<86?1:2]+"/Prop"),new Vector2(x,.5f),-3);
                if(x>=32 && x<86)
                {
                    Glow(prop.transform,Color.cyan);
                    Draw("Stalactite",prop.sprite,new Vector2(x,6),-4).flipY=true;
                }
            }
            Art("Environments/Signal/Thorns");
            var dust=new GameObject("Stardust").AddComponent<ParticleSystem>();
            dust.Stop();
            dust.transform.SetParent(view.transform,false); dust.transform.localPosition=new Vector3(0,0,11);
            var main=dust.main; main.startSize=.04f; main.startSpeed=.16f; main.maxParticles=55; main.startColor=new Color(.5f,.8f,1,.6f);
            var shape=dust.shape; shape.shapeType=ParticleSystemShapeType.Box; shape.scale=new Vector3(23,12,.1f);
            var render=dust.GetComponent<ParticleSystemRenderer>();
            render.sharedMaterial=para.layers[0].sharedMaterial; render.sortingOrder=-8;
            if(!EditorSceneManager.SaveScene(scene)) throw new Exception("Save failed");
        }
        finally {SceneManager.SetActiveScene(old);EditorSceneManager.CloseScene(scene,true);}
        string error=AssetDatabase.MoveAsset(staging,ScenePath);
        if(error.Length>0) throw new Exception(error);
        if(!EditorBuildSettings.scenes.Any(s=>s.path==ScenePath))
            EditorBuildSettings.scenes=EditorBuildSettings.scenes.Append(new EditorBuildSettingsScene(ScenePath,true)).ToArray();
        AssetDatabase.SaveAssets();
    }
}
