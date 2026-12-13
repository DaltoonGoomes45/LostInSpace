using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using LostInSpace.Core;
using LostInSpace.UI;

internal static class MenuBuilder
{
    public const string Path="Assets/Scenes/MainMenu.unity";
    [InitializeOnLoadMethod]
    static void Init()=>EditorApplication.delayCall+=()=>{
        const string request="Library/Menu.request";
        if(!File.Exists(request)||EditorApplication.isPlayingOrWillChangePlaymode)return;
        File.Delete(request);
        Build();
        MenuCheck.Run();
    };
    [MenuItem("Tools/Lost in Space/Create Missing Main Menu")]
    public static void Build()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.sceneCount!=1 || SceneManager.GetActiveScene().isDirty)return;
        if(!AssetDatabase.IsValidFolder("Assets/Resources"))AssetDatabase.CreateFolder("Assets","Resources");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
        var old=SceneManager.GetActiveScene();
        SceneManager.SetActiveScene(scene);
        try
        {
            const string path="Assets/Resources/SignalAudio.prefab";
            if(!File.Exists(path))
            {
                var go=new GameObject("SignalAudio",typeof(AudioListener));
                var a=go.AddComponent<SignalAudio>();
                a.music=go.AddComponent<AudioSource>(); a.effects=go.AddComponent<AudioSource>();
                a.music.playOnAwake=a.effects.playOnAwake=false;
                a.music.loop=true;a.music.volume=.34f;a.effects.volume=.78f;
                a.music.clip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/Orbit.wav");
                a.clips=Enum.GetNames(typeof(Cue)).Select(id=>AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/"+id+".wav")).ToArray();
                if(!a.music.clip||a.clips.Any(c=>!c))throw new IOException("Missing audio");
                PrefabUtility.SaveAsPrefabAsset(go,path);
                UnityEngine.Object.DestroyImmediate(go);
            }
            if(!File.Exists(Path))
            {
                Layout();
                if(!EditorSceneManager.SaveScene(scene,Path))throw new IOException(Path);
            }
        }
        finally {SceneManager.SetActiveScene(old);EditorSceneManager.CloseScene(scene,true);}
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Path,true)}.Concat(EditorBuildSettings.scenes.Where(s=>s.path!=Path)).ToArray();
        AssetDatabase.SaveAssets();
    }
    static RectTransform Rect(Transform p,string name,float x,float y,float w,float h)
    {
        var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(p,false);r.anchorMin=new Vector2(x,y);r.anchorMax=new Vector2(x+w,y+h);
        r.offsetMin=r.offsetMax=Vector2.zero;return r;
    }
    static Text Label(Transform p,string title,float x,float y,float w,float h,int size,Color color,TextAnchor alignment=TextAnchor.MiddleLeft)
    {
        var t=Rect(p,title,x,y,w,h).gameObject.AddComponent<Text>();
        t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.text=title;t.fontSize=size;t.color=color;t.alignment=alignment;t.raycastTarget=false;
        t.resizeTextForBestFit=true;t.resizeTextMinSize=12;t.resizeTextMaxSize=size;
        return t;
    }
    static Image Panel(Transform p,string name,float x,float y,float w,float h,Color color)
    {
        var im=Rect(p,name,x,y,w,h).gameObject.AddComponent<Image>();im.color=color;return im;
    }
    static Button ActionButton(Transform parent,string title,float y,bool primary=false)
    {
        var im=Panel(parent,title,0,y,1,.245f,primary?new Color(.12f,.87f,1):new Color(.13f,.19f,.33f));
        var button=im.gameObject.AddComponent<Button>();button.targetGraphic=im;
        var colors=button.colors;colors.highlightedColor=new Color(.75f,.9f,1);colors.pressedColor=Color.gray;button.colors=colors;
        Label(im.transform,title,.06f,0,.86f,1,38,primary?new Color(.02f,.07f,.16f):Color.white).fontStyle=FontStyle.Bold;
        Label(im.transform,">",.89f,0,.1f,1,36,primary?Color.black:Color.cyan);
        return button;
    }
    static Slider Volume(Transform p,string title,float y)
    {
        Label(p,title,.074f,y,.09f,.055f,28,Color.white);
        var track=Panel(p,title+" volume",.17f,y,.205f,.055f,Color.clear);
        var slider=track.gameObject.AddComponent<Slider>();
        Panel(track.transform,"Track",0,.42f,1,.16f,new Color(.25f,.32f,.5f));
        slider.fillRect=Panel(track.transform,"Fill",0,.42f,1,.16f,Color.cyan).rectTransform;
        var knob=Panel(track.transform,"Handle",0,.2f,0,.6f,Color.white);
        knob.rectTransform.sizeDelta=new Vector2(18,0);
        slider.handleRect=knob.rectTransform;slider.targetGraphic=knob;
        return slider;
    }
    static void Layout()
    {
        var camera=new GameObject("Main Camera").AddComponent<Camera>();
        camera.tag="MainCamera";camera.orthographic=true;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;
        camera.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
        new GameObject("Event System",typeof(EventSystem),typeof(InputSystemUIInputModule));
        var root=new GameObject("Main Menu",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        root.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
        var scale=root.GetComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scale.referenceResolution=new Vector2(1920,1080);scale.matchWidthOrHeight=.5f;
        var p=root.transform;
        for(int i=0;i<2;i++)
        {
            var bg=Panel(p,"Planet "+i,0,0,1,1,Color.white);
            bg.sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Backgrounds/Planet"+i+".png");
            var fit=bg.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode=AspectRatioFitter.AspectMode.EnvelopeParent;fit.aspectRatio=4f/3;
        }
        var hero=Panel(p,"Orion",.68f,.17f,.16f,.3f,Color.white);
        hero.sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Characters/Signal/Idle0.png");
        hero.preserveAspect=true;hero.transform.localRotation=Quaternion.Euler(0,0,-14);
        Panel(p,"Console",0,0,.45f,1,new Color(.025f,.045f,.105f,.94f));
        Panel(p,"Stripe",.074f,.889f,.048f,.008f,new Color(1,.67f,.23f));
        Label(p,"LOST IN SPACE",.071f,.759f,.365f,.115f,86,Color.white).fontStyle=FontStyle.Bold;
        Label(p,"THE LAST SIGNAL",.074f,.705f,.32f,.066f,43,Color.cyan);
        var menu=root.AddComponent<SignalMenu>();
        menu.home=Rect(p,"Actions",.074f,.355f,.30f,.30f).gameObject;
        menu.play=ActionButton(menu.home.transform,"Jogar",.75f,true);
        menu.controls=ActionButton(menu.home.transform,"Controles",.39f);
        menu.quit=ActionButton(menu.home.transform,"Sair",.03f);
        menu.instructions=Rect(p,"Instructions",.074f,.355f,.30f,.30f).gameObject;
        Label(menu.instructions.transform,"A/D ou setas   ·   Movimentação\nShift esquerdo   ·   Corrida\nEspaço   ·   Pulo\nW/S ou setas verticais   ·   Escalada",0,.32f,1,.68f,32,Color.white);
        menu.back=ActionButton(menu.instructions.transform,"Voltar",.03f,true);
        menu.instructions.SetActive(false);
        menu.music=Volume(p,"Música",.245f);menu.effects=Volume(p,"Efeitos",.177f);
        Label(p,"Desenvolvido por Adalton Gomes Gerino",.074f,.085f,.35f,.04f,25,Color.white);
        Label(p,"Game Development — UniFECAF",.074f,.045f,.33f,.04f,25,new Color(.66f,.77f,.91f));
        menu.version=Label(p,"v"+Application.version,.89f,.045f,.08f,.04f,24,Color.white,TextAnchor.MiddleRight);
    }
}
