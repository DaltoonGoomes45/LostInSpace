using System.IO;
using System.Linq;
using System.Collections.Generic;
using LostInSpace.Core;
using LostInSpace.Enemies;
using LostInSpace.Environment;
using LostInSpace.Player;
using LostInSpace.UI;
using LostInSpace.Collectibles;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

internal static class LevelBuilder
{
    public static string PathFor(int n) => $"Assets/Scenes/Level0{n}.unity";
    [InitializeOnLoadMethod]
    static void Init() => EditorApplication.delayCall += () =>
    {
        const string file="Library/Levels.request";
        if (!File.Exists(file) || EditorApplication.isPlayingOrWillChangePlaymode) return;
        File.Delete(file);
        Build();
        LevelCheck.Run();
    };
    [MenuItem("Tools/Lost in Space/Create Missing Campaign")]
    public static void Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        var previous=SceneManager.GetActiveScene();
        if (SceneManager.sceneCount!=1 || previous.isDirty || string.IsNullOrEmpty(previous.path)) return;
        string restore=previous.path;
        for(int n=1;n<=3;n++)
        {
            if(File.Exists(PathFor(n))) continue;
            var path=AssetDatabase.GenerateUniqueAssetPath("Assets/Scenes/LevelWork.unity");
            if(!AssetDatabase.CopyAsset(SignalBuilder.ScenePath,path)) throw new IOException(path);
            var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
            try
            {
                SceneManager.SetActiveScene(scene);
                Assemble(scene,n);
                if(!EditorSceneManager.SaveScene(scene)) throw new IOException(path);
            }
            finally { EditorSceneManager.OpenScene(restore,OpenSceneMode.Single); }
            var error=AssetDatabase.MoveAsset(path,PathFor(n));
            if(error.Length>0) throw new IOException(error);
        }
        var list=Enumerable.Range(1,3).Select(n=>new EditorBuildSettingsScene(PathFor(n),true)).ToList();
        if (System.IO.File.Exists(MenuBuilder.Path)) list.Insert(0,new EditorBuildSettingsScene(MenuBuilder.Path,true));
        list.AddRange(EditorBuildSettings.scenes.Where(s=>!list.Any(l=>l.path==s.path)).ToArray());
        EditorBuildSettings.scenes=list.ToArray();
        AssetDatabase.SaveAssets();
    }
    static void Assemble(Scene scene,int n)
    {
        var roots=scene.GetRootGameObjects();
        T Get<T>() where T:Component => roots.Select(r=>r.GetComponent<T>()).First(c=>c);
        var session=Get<GameplaySession>();
        var hud=Get<GameplayHUD>();
        var sky=Get<SignalParallax>();
        var follow=Get<CameraFollow2D>();
        var keep=new HashSet<GameObject>{session.gameObject,hud.gameObject,sky.gameObject,follow.gameObject,session.Player.gameObject,
            session.Player.GetComponent<OrionRespawn>().SpawnPoint.gameObject,sky.layers[0].gameObject,sky.layers[1].gameObject};
        string biome=new[]{"Planet","Caves","Station"}[n-1];
        string title=new[]{"O Planeta Desconhecido","Cavernas de Energia","A Estação Abandonada"}[n-1];
        string part=new[]{"energia","propulsão","navegação"}[n-1];
        int count=5+5*n;
        EnemyTestBuilder.Mask(session,"level",n);
        EnemyTestBuilder.Mask(session,"totalCells",count);
        sky.boundaries=n==1?new[]{999f,1000f}:n==2?new[]{-999f,999f}:new[]{-1000f,-999f};
        for(int i=0;i<2;i++) sky.layers[i].sprite=sky.backgrounds[2*(n-1)+i];
        var label=Object.Instantiate(hud.transform.Find("Controls"),hud.transform);
        label.name="Mission";
        label.SetSiblingIndex(1);
        var rect=(RectTransform)label;
        rect.anchorMin=Vector2.up; rect.anchorMax=Vector2.one;
        rect.offsetMin=new Vector2(0,-161);rect.offsetMax=new Vector2(0,-100);
        label.GetComponentInChildren<Text>().text=$"FASE 0{n}   •   {title}     /     Recupere o módulo de {part}";
        Sprite Art(string id)=>AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Environments/"+id+".png");
        var deck=Art(biome+"/Deck");
        SpriteRenderer Draw(string name,Sprite sprite,float x,float y,float width,float height,int order)
        {
            var sr=new GameObject(name).AddComponent<SpriteRenderer>();
            sr.transform.position=new Vector2(x,y); sr.sprite=sprite; sr.sortingOrder=order;
            sr.drawMode=SpriteDrawMode.Tiled; sr.size=new Vector2(width,height);
            return sr;
        }
        void Floor(float x,float top,float width,float height=1)
        {
            var tile=Draw("Ground",deck,x,top-height/2,width,height,0);
            tile.gameObject.layer=LayerMask.NameToLayer("Ground");
            tile.gameObject.AddComponent<BoxCollider2D>().size=tile.size;
        }
        GameObject Copy<T>(float x,float y,string name) where T:Component
        {
            var obj=Object.Instantiate(Get<T>().gameObject,new Vector2(x,y),Quaternion.identity);
            obj.name=name;
            return obj;
        }
        void Sign(float x,float y,string value)
        {
            var t=new GameObject("Message").AddComponent<TextMesh>();
            t.transform.position=new Vector2(x,y); t.fontSize=48; t.characterSize=.075f;
            t.text=value; t.anchor=TextAnchor.MiddleCenter; t.alignment=TextAlignment.Center;
            t.GetComponent<MeshRenderer>().sortingOrder=2;
        }
        Sign(4,3.6f,new[]{"A nave de Orion caiu. Encontre o módulo de energia.\nColete células para ganhar pontos. Pule com Espaço.",
            "Energia recuperada! Procure o propulsor nas cavernas.\nEspere a plataforma se aproximar antes de saltar.",
            "Último componente! Atravesse a segurança da estação.\nSalte os disparos e espere o laser apagar."}[n-1]);
        Floor(-.5f,10,1,11);
        float start=0;
        for(int i=0;i<count;i++)
        {
            bool tower=n==3 && (i==3 || i==10 || i==16);
            bool cp=n==1?i==5:i==count/3 || i==2*count/3;
            bool ladder=!cp && !tower && (i==1 || i==count-2 || i==7 || i==12);
            bool bridge=n>1 && (i==4 || i==9 || (n==3 && i==14));
            float width=tower?32: n==2?21:16;
            float end=start+width, mid=start+width/2;
            Floor(mid,0,width);
            Draw("Scenery",Art(biome+"/Prop"),start+1,.5f,1,1,-3);
            float cx=mid,cy=1;
            if(cp)
            {
                Copy<Checkpoint2D>(start+5,.8f,"Checkpoint "+i);
                Sign(start+5,3,"Ponto de retorno");
            }
            else if(ladder)
            {
                var rail=Draw("Ladder",Art("Signal/Rail"),mid-2,2.6f,1,5.2f,-1);
                rail.gameObject.layer=LayerMask.NameToLayer("Ladder");
                var box=rail.gameObject.AddComponent<BoxCollider2D>();box.size=rail.size;box.isTrigger=true;
                rail.gameObject.AddComponent<OrionLadder>();
                Floor(mid+1,3.5f,4,3.5f);
                cx=mid+1;cy=4.5f;
                if(i==1) Sign(mid-5,3.7f,"W / S na escada\nSaia pela direita");
            }
            else if(tower)
            {
                Floor(mid-12,.95f,1,.95f); Floor(mid+12,.95f,1,.95f);
                Copy<Sentry2D>(mid,.7f,"Sentry "+i);
                cx=mid+5;
            }
            else if(i>0 && i<count-1)
            {
                if(n==3 && i%2==0)
                {
                    var laser=Copy<TimedLaser2D>(mid,1.5f,"Laser "+i);
                    laser.transform.localScale=new Vector3(.25f,3,1);cx=mid+3;
                }
                else if(n>1 && i%3==2)
                {
                    var spikes=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Environment/Spikes.prefab"),scene);
                    spikes.transform.position=new Vector2(mid,0);
                    foreach(var tooth in spikes.GetComponentsInChildren<SpriteRenderer>()) tooth.enabled=false;
                    var thorns=Draw("Thorns",Art("Signal/Thorns"),mid,.23f,1,1,2);
                    thorns.transform.localScale=new Vector3(1.4f,.46f,1);cy=2.2f;
                }
                else if(n==3 || (n==2 && i%2==0))
                {
                    var drone=Copy<DronePatrol2D>(mid-3,1.5f,"Drone "+i);
                    var path=new SerializedObject(drone.GetComponent<WaypointMotion2D>());
                    path.FindProperty("points").GetArrayElementAtIndex(1).vector2Value=new Vector2(5,2);
                    path.ApplyModifiedPropertiesWithoutUndo();cx=mid+4;
                }
                else
                {
                    Floor(mid,1.7f,6,.5f);
                    Copy<SlimePatrol2D>(mid,2.05f,"Slime "+i);cx=mid+2.6f;cy=2.7f;
                }
            }
            var cell=Copy<EnergyCell>(cx,cy,"Cell "+i);
            var data=new SerializedObject(cell.GetComponent<EnergyCell>());
            data.FindProperty("persistentId").stringValue=$"Level0{n}/{i}";
            data.ApplyModifiedPropertiesWithoutUndo();
            if(i==count-1)
            {
                var goal=Draw("Ship module",Art("Station/Prop"),end-3,1,1,1,3);
                goal.transform.localScale=Vector3.one*1.6f;
                var trigger=goal.gameObject.AddComponent<BoxCollider2D>(); trigger.isTrigger=true;
                goal.gameObject.AddComponent<ShipModule>().session=session;
                Sign(end-3,3,"MÓDULO DE "+part.ToUpperInvariant()+"\nToque para recuperar");
                Floor(end+.5f,10,1,11);
                EnemyTestBuilder.Vector(follow,"maximum",new Vector2(end+4,15));
                break;
            }
            if(bridge)
            {
                var platform=Copy<MovingPlatform2D>(end+1,0,"Crossing "+i);
                var path=new SerializedObject(platform.GetComponent<WaypointMotion2D>());
                path.FindProperty("points").GetArrayElementAtIndex(1).vector2Value=new Vector2(6,0);
                path.ApplyModifiedPropertiesWithoutUndo();
            }
            start=end+(bridge?8:n==1?1.6f:n==2?2:2.4f);
        }
        var pit=new GameObject("Fall zone");
        pit.transform.position=new Vector2(250,-5);
        var zone=pit.AddComponent<BoxCollider2D>();zone.size=new Vector2(540,6);zone.isTrigger=true;
        pit.AddComponent<RespawnZone2D>();
        foreach(var root in roots)
            if(!keep.Contains(root) && root.name!="Global Light 2D" && root.name!="Event System")
                Object.DestroyImmediate(root);
    }
}
