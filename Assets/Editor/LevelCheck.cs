using System;
using System.IO;
using System.Linq;
using LostInSpace.Core;
using LostInSpace.Enemies;
using LostInSpace.Environment;
using LostInSpace.Player;
using LostInSpace.Collectibles;
using LostInSpace.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Object=UnityEngine.Object;

[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
internal static class LevelCheck
{
    const string Active="Signal.CampaignCheck";
    static int phase;
    static float since;
    static string report;
    static Vector2 initial;
    static EnergyProjectile2D bolt;
    static int shots;
    static Keyboard keyboard;
    [InitializeOnLoadMethod]
    static void Init()
    {
        EditorApplication.update+=Tick;
        EditorApplication.playModeStateChanged+=mode=>{
            if(!SessionState.GetBool(Active,false)) return;
            if(mode==PlayModeStateChange.EnteredPlayMode){keyboard=InputSystem.AddDevice<Keyboard>("LevelTest"); report=""; Next(0);}
            if(mode==PlayModeStateChange.ExitingPlayMode && keyboard!=null && keyboard.added) InputSystem.RemoveDevice(keyboard);
            if(mode==PlayModeStateChange.EnteredEditMode){SessionState.SetBool(Active,false);EditorSceneManager.OpenScene(LevelBuilder.PathFor(1));}
        };
    }
    [MenuItem("Tools/Lost in Space/Validate Campaign")]
    public static void Run()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.sceneCount!=1 || SceneManager.GetActiveScene().isDirty) return;
        EditorSceneManager.OpenScene(LevelBuilder.PathFor(1));
        SessionState.SetBool(Active,true);
        EditorApplication.EnterPlaymode();
    }
    static void Next(int value){phase=value;since=Time.realtimeSinceStartup;}
    static void Check(bool ok,string label)
    {
        if(!ok) throw new Exception("Phase "+phase+" "+label);
        report+="PASS "+label+"\n";
    }
    static T[] All<T>() where T:Component => Object.FindObjectsByType<T>().OrderBy(x=>x.transform.position.x).ToArray();
    static void Tick()
    {
        if(!SessionState.GetBool(Active,false)||!EditorApplication.isPlaying||EditorApplication.isPaused||phase<0)return;
        try
        {
            float t=Time.realtimeSinceStartup-since;
            if(t>14) throw new Exception("Timeout "+phase);
            if(t<.32f)return;
            var s=Object.FindAnyObjectByType<GameplaySession>();
            if(!s)return;
            var h=s.Player;
            var hud=Object.FindAnyObjectByType<GameplayHUD>();
            void Move(Vector2 pos)
            {
                h.GetComponent<OrionController>().ResetMovementState();
                h.GetComponent<Rigidbody2D>().position=pos;h.transform.position=pos;
                Physics2D.SyncTransforms();Object.FindAnyObjectByType<CameraFollow2D>().SnapToTarget();
            }
            void StartLevel(int n,int score)
            {
                int cells=5+5*n;
                Check(s.Level==n && h.Lives==3 && s.Progress.Score==score && s.Progress.Collected==0 && All<EnergyCell>().Length==cells && hud.CellsText.EndsWith("/ "+cells),"Level "+n+" HUD, cells, lives and score "+score);
                var cps=All<Checkpoint2D>();
                Check(cps.Length==(n==1?1:2)&&cps.All(c=>!c.IsActive&&h.GetComponent<OrionRespawn>().TryFindSafePosition(c.SafeSpawn.position,out _)),"Safe checkpoints");
                Check(All<Animator>().All(a=>a.isInitialized && a.GetComponent<SpriteRenderer>().sprite),"Animators");
                Check(n==1?All<SlimePatrol2D>().Length>0:All<DronePatrol2D>().Length>0&&All<MovingPlatform2D>().Length>0,"Actors");
            }
            void Retry()=>hud.GetComponentInChildren<Button>(true).onClick.Invoke();
            var tower=All<Sentry2D>().FirstOrDefault();
            Vector2 center=tower?(Vector2)tower.transform.position:Vector2.zero;
            switch(phase)
            {
                case 0:StartLevel(1,0);Move(All<EnergyCell>()[0].transform.position);Next(1);break;
                case 1:Check(s.Progress.Score==100,"Cell");Move(All<ShipModule>()[0].transform.position);Next(2);break;
                case 2:StartLevel(2,100);Move(All<Checkpoint2D>()[0].transform.position);Next(3);break;
                case 3:Check(All<Checkpoint2D>()[0].IsActive,"Checkpoint trigger");Move(All<EnergyCell>()[0].transform.position);Next(4);break;
                case 4:Check(s.Progress.Score==200,"Second level points");h.TakeDamage(3);Next(5);break;
                case 5:Check(s.IsGameOver&&hud.GameOverVisible,"Game Over");Retry();Next(6);break;
                case 6:StartLevel(2,100);Move(All<ShipModule>()[0].transform.position);Next(7);break;
                case 7:StartLevel(3,100);Move(center+Vector2.left*10);Next(8);break;
                case 8:
                    if(t<2.9f)break;
                    Check(tower.ShotsFired==1 && h.Lives==3 && All<EnergyProjectile2D>().Any(b=>b.Speed==8),"Shot at 10 units");
                    Next(9);break;
                case 9:
                    if(h.Lives==3)break;
                    Check(h.Lives==2&&!h.TakeDamage(),"Ranged hit and immunity");
                    Move(center+Vector2.right*14);Next(21);break;
                case 21: Move(center+Vector2.right*.96f);Next(10);break;
                case 10:
                    if(t<1.5f)break;
                    Check(h.Lives==2,"No contact damage");
                    Move(center+Vector2.right*10);Next(11);break;
                case 11:
                    if(All<EnergyProjectile2D>().Length==0)break;
                    bolt=All<EnergyProjectile2D>()[0];
                    if (bolt.transform.position.x < center.x+6) break;
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.Space));Next(12);break;
                case 12:
                    if(t<.54f)break;
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState());
                    Check(bolt && bolt.transform.position.x>center.x+10 && h.Lives==2 && h.transform.position.y>1.5f,$"Jump dodge, bolt {bolt?.transform.position}, player {h.transform.position}, lives {h.Lives}");
                    Move(center+Vector2.left*14);Next(13);break;
                case 13:
                    if(t<1.3f)break;
                    Check(!bolt,"Cover absorbs bolt");
                    var wall=new GameObject("Temporary cover").AddComponent<BoxCollider2D>();
                    wall.gameObject.layer=LayerMask.NameToLayer("Ground");wall.size=new Vector2(1,4);wall.transform.position=center+Vector2.left*4;
                    Move(center+Vector2.left*9);shots=tower.ShotsFired;Next(14);break;
                case 14:
                    if(t<2.9f)break;
                    Check(shots==tower.ShotsFired && h.Lives==2,"Solid cover blocks line of sight");
                    initial=new Vector2(10,10);
                    bolt=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/SignalBolt.prefab"),initial,Quaternion.identity).GetComponent<EnergyProjectile2D>();
                    bolt.Launch(Vector2.right);Next(15);break;
                case 15:
                    if(t<1.8f)break;
                    Check(bolt && bolt.transform.position.x-initial.x>13 && bolt.transform.position.x-initial.x<=16.01f,"Range before cutoff");
                    Next(16);break;
                case 16:
                    Check(!bolt,"Range cutoff");Move(center+Vector2.right*8);h.TakeDamage(3);shots=tower.ShotsFired;Next(17);break;
                case 17:
                    if(t<2.7f)break;
                    Check(s.IsGameOver && tower.ShotsFired==shots,"Game Over stops shots");Retry();Next(18);break;
                case 18:StartLevel(3,100);Move(All<ShipModule>()[0].transform.position);Next(19);break;
                case 19:Check(s.Won&&hud.GameOverVisible&&hud.GetComponentsInChildren<Text>().Any(x=>x.text.Contains("MISSÃO CONCLUÍDA")),"Victory");Retry();Next(20);break;
                case 20:StartLevel(1,0);Finish("PASS");break;
            }
        }
        catch(Exception error){Finish(error.ToString());}
    }
    static void Finish(string result)
    {
        phase=-1;File.WriteAllText("Logs/Stage07.txt",report+"RESULT "+result);
        Debug.Log("Campaign check "+result);EditorApplication.ExitPlaymode();
    }
}
