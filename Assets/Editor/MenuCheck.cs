using System;
using System.Linq;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using LostInSpace.Core;
using LostInSpace.UI;
using LostInSpace.Player;
using LostInSpace.Enemies;
using LostInSpace.Environment;
using LostInSpace.Collectibles;
using Object=UnityEngine.Object;

[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
internal static class MenuCheck
{
    const string Active="Signal.MenuCheck";
    static int phase=-1, heard;
    static Keyboard keyboard;
    static float since,last;
    static SignalAudio audio;
    static string report;
    [InitializeOnLoadMethod]
    static void Setup()
    {
        EditorApplication.update+=Tick;
        EditorApplication.playModeStateChanged+=mode=>{
            if(!SessionState.GetBool(Active,false))return;
            if(mode==PlayModeStateChange.EnteredPlayMode){keyboard=InputSystem.AddDevice<Keyboard>("MenuTest");heard=0;report="";last=0;Next(0);}
            if(mode==PlayModeStateChange.ExitingPlayMode && keyboard!=null && keyboard.added)InputSystem.RemoveDevice(keyboard);
            if(mode==PlayModeStateChange.EnteredEditMode){SessionState.SetBool(Active,false);EditorSceneManager.OpenScene(MenuBuilder.Path);}
        };
    }
    [MenuItem("Tools/Lost in Space/Validate Menu and Audio")]
    public static void Run()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty)return;
        EditorSceneManager.OpenScene(MenuBuilder.Path);
        SessionState.SetBool(Active,true);EditorApplication.EnterPlaymode();
    }
    static void Next(int step){phase=step;since=Time.realtimeSinceStartup;}
    static void Check(bool ok,string label)
    {
        if(!ok)throw new Exception("Step "+phase+" "+label);
        report+="PASS "+label+"\n";
    }
    static T Find<T>() where T:Component => Object.FindAnyObjectByType<T>();
    static void Tick()
    {
        if(!SessionState.GetBool(Active,false)||phase<0||!EditorApplication.isPlaying||EditorApplication.isPaused)return;
        float elapsed=Time.realtimeSinceStartup-since;
        if(elapsed<.55f)return;
        try
        {
            var menu=Find<SignalMenu>();
            var session=Find<GameplaySession>();
            var hud=Find<GameplayHUD>();
            if(phase==0)
            {
                audio=SignalAudio.Instance;
                if(elapsed<5f && (!audio || !audio.music.isPlaying || audio.music.time<=0))return;
                audio.Played+=cue=>heard|=1<<(int)cue;
                Check(menu && audio.clips.Length==10 && audio.clips.All(c=>c && c.loadState==AudioDataLoadState.Loaded),"Menu and ten loaded cues");
                menu.music.value=.22f;menu.effects.value=.65f;
            }
            if(phase==10 && elapsed<1.3f)return;
            if(phase==8 && elapsed<3.1f)return;
            if(phase==9 && elapsed<4.3f)return;
            if(!audio || SignalAudio.Instance!=audio || Object.FindObjectsByType<SignalAudio>().Length!=1 ||
               Object.FindObjectsByType<AudioListener>().Length!=1 || !audio.music.loop || !audio.music.isPlaying ||
               (audio.music.time<=last && last<audio.music.clip.length-2f) || audio.music.volume!=.22f || audio.effects.volume!=.65f)
                throw new Exception("Audio continuity / volume at "+phase+" time "+audio.music.time+" previous "+last);
            last=audio.music.time;
            void Move(Vector2 pos)
            {
                var h=session.Player;
                h.GetComponent<OrionController>().ResetMovementState();
                h.GetComponent<Rigidbody2D>().position=pos;h.transform.position=pos;Physics2D.SyncTransforms();
            }
            void Return()=>hud.GetComponentsInChildren<Button>().Single(b=>b.name=="Main Menu").onClick.Invoke();
            if(phase==3 || phase==7 || phase==8)
            {
                var actors=Object.FindObjectsByType<Animator>();
                Check(actors.Length>1 && actors.All(a=>a.isInitialized && a.GetComponent<SpriteRenderer>().sprite && a.GetCurrentAnimatorStateInfo(0).normalizedTime>0),"Active animations level "+session.Level);
            }
            switch(phase)
            {
                case 0:menu.controls.onClick.Invoke();Check(menu.instructions.activeSelf && audio.effects.isPlaying,"Controls and selection audio");break;
                case 1:menu.back.onClick.Invoke();Check(menu.home.activeSelf,"Back");break;
                case 2:menu.play.onClick.Invoke();break;
                case 3:Check(session.Level==1&&session.Progress.Score==0,"New run");InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.Space));Next(21);return;
                case 21:InputSystem.QueueStateEvent(keyboard,new KeyboardState());Move(Object.FindObjectsByType<EnergyCell>().OrderBy(c=>c.transform.position.x).First().transform.position);Next(4);return;
                case 4:Check(session.Progress.Score==100,"Cell");Move(Find<Checkpoint2D>().transform.position);break;
                case 5:Check(Find<Checkpoint2D>().IsActive,"Checkpoint");Move(new Vector2(17,-3));break;
                case 6:Check(Vector2.Distance(session.Player.transform.position,Find<Checkpoint2D>().SafeSpawn.position)<2,"Respawn");Check(session.Player.Lives==2,"Fall");Move(Find<ShipModule>().transform.position);break;
                case 7:Check(session.Level==2&&session.Progress.Score==100,"Level 2");Move(Find<ShipModule>().transform.position);break;
                case 8:Check(session.Level==3&&session.Progress.Score==100,"Level 3");Move(Find<Sentry2D>().transform.position+Vector3.left*9);break;
                case 9:Check(session.Player.Lives==2,"Sentry damage");break;
                case 10:session.Player.TakeDamage(3);break;
                case 11:Check(session.IsGameOver,"Game Over");hud.GetComponentsInChildren<Button>().Single(b=>b.name=="Retry").onClick.Invoke();break;
                case 12:Check(session.Level==3 && session.Player.Lives==3 && session.Progress.Score==100,"Retry");session.Player.TakeDamage(3);break;
                case 13:Return();break;
                case 14:Check(menu && menu.music.value==.22f && menu.effects.value==.65f,"Return from defeat and sliders");menu.play.onClick.Invoke();break;
                case 15:Check(session.Level==1 && session.Progress.Score==0 && session.Player.Lives==3,"Reset");Move(Find<ShipModule>().transform.position);break;
                case 16:Move(Find<ShipModule>().transform.position);break;
                case 17:Move(Find<ShipModule>().transform.position);break;
                case 18:Check(session.Won,"Victory");Return();break;
                case 19:Check(menu && Time.timeScale==1,"Return from victory");menu.play.onClick.Invoke();break;
                case 20:
                    Check(session.Level==1&&session.Progress.Score==0&&session.Player.Lives==3,"Fresh run after victory");
                    Check(heard==1023,"Ten cues "+heard);
                    SceneManager.LoadScene("MainMenu");Next(22);return;
                case 22:
                    Check(menu.version.text=="v"+Application.version,"Menu version "+Application.version);
                    menu.quit.onClick.Invoke();
                    Finish("PASS audio continuity, singleton and volumes",true);return;
            }
            Next(phase+1);
        }
        catch(Exception ex){Finish(ex.ToString());}
    }
    static void Finish(string result,bool quitting=false)
    {
        phase=-1;File.WriteAllText("Logs/Stage08.txt",report+"RESULT "+result);
        Debug.Log("Menu test "+result);if(!quitting)EditorApplication.ExitPlaymode();
    }
}
