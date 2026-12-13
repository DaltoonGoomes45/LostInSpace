using System;
using System.Linq;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using LostInSpace.UI;

internal static class Release09
{
    const string Pending = "LostInSpace.Release09";
    const string Log = "Logs/Stage09.txt";
    static readonly string[] Scenes = {"Assets/Scenes/MainMenu.unity","Assets/Scenes/Level01.unity","Assets/Scenes/Level02.unity","Assets/Scenes/Level03.unity"};

    [InitializeOnLoadMethod]
    static void Setup()
    {
        EditorApplication.delayCall += () => {
            const string request = "Library/Release09.request";
            if (!File.Exists(request) || EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete(request);
            try { Prepare(); } catch(Exception e) { File.AppendAllText(Log,e.ToString()); }
        };
        EditorApplication.playModeStateChanged += state => {
            if (state != PlayModeStateChange.EnteredEditMode || !SessionState.GetBool(Pending,false)) return;
            SessionState.SetBool(Pending,false);
            EditorApplication.delayCall += () => {
                try {
                    var results=File.ReadAllText("Logs/Stage08.txt");
                    File.AppendAllText(Log,results+"\n");
                    if(results.Contains("RESULT PASS") && results.Contains("PASS Menu version 1.0.0")) Export();
                } catch(Exception e) { File.AppendAllText(Log,e.ToString()); }
            };
        };
    }

    static void Prepare()
    {
        File.WriteAllText(Log,Application.unityVersion+"\n");
        if (SceneManager.sceneCount!=1 || SceneManager.GetActiveScene().isDirty || Application.unityVersion!="6000.7.0f1")
            throw new Exception("Check open scene and Unity version");
        PlayerSettings.companyName="Adalton Gomes Gerino";
        PlayerSettings.productName="Lost in Space";
        PlayerSettings.bundleVersion="1.0.0";
        PlayerSettings.fullScreenMode=FullScreenMode.FullScreenWindow;
        PlayerSettings.defaultIsNativeResolution=true;
        PlayerSettings.resizableWindow=true;
        PlayerSettings.allowFullscreenSwitch=true;
        PlayerSettings.defaultScreenWidth=1920;
        PlayerSettings.defaultScreenHeight=1080;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
        EditorUserBuildSettings.development=false;
        EditorUserBuildSettings.allowDebugging=false;
        EditorBuildSettings.scenes=Scenes.Select(p=>new EditorBuildSettingsScene(p,true)).ToArray();
        var menu=EditorSceneManager.OpenScene(Scenes[0]);
        var version=UnityEngine.Object.FindAnyObjectByType<SignalMenu>().version;
        version.text=version.name="v1.0.0";
        EditorSceneManager.MarkSceneDirty(menu);
        if (!EditorSceneManager.SaveScene(menu)) throw new IOException("Menu");
        AssetDatabase.SaveAssets();
        foreach(var path in Scenes)
        {
            var scene=EditorSceneManager.OpenScene(path);
            int count=0;
            foreach(var c in scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Component>(true)))
            {
                if(!c) throw new Exception("Missing script "+path);
                count++;
                using(var so=new SerializedObject(c))
                {
                    var it=so.GetIterator();
                    while(it.Next(true))
                        if(it.propertyType==SerializedPropertyType.ObjectReference && !it.objectReferenceValue && it.objectReferenceEntityIdValue!=default)
                            throw new Exception(path+" "+c.name+" "+it.propertyPath);
                }
            }
            File.AppendAllText(Log,path+" OK components "+count+"\n");
        }
        File.WriteAllText("Logs/Stage08.txt","Running");
        SessionState.SetBool(Pending,true);
        MenuCheck.Run();
    }

    static void Export()
    {
        const string folder="Builds/Fullscreen/LostInSpace_v1.0.0";
        if(Directory.Exists(folder)) throw new IOException("Existing build");
        File.AppendAllText(Log,"Exited Play Mode. Building Windows x64 Mono\n");
        var report=BuildPipeline.BuildPlayer(Scenes,folder+"/LostInSpace.exe",BuildTarget.StandaloneWindows64,BuildOptions.StrictMode);
        var s=report.summary;
        File.AppendAllText(Log,$"{s.result} errors={s.totalErrors} warnings={s.totalWarnings} bytes={s.totalSize} options={s.options}\n");
    }
}
