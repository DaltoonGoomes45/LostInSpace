using LostInSpace.Core;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
namespace LostInSpace.UI
{
    public sealed class SignalMenu : MonoBehaviour
    {
        public Button play, controls, back, quit;
        public GameObject home, instructions;
        public Slider music, effects;
        public Text version;
        bool loading;
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        // Apply once per launch, even when the previous session ended in a window.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void StartFullscreen()
        {
            var display = Screen.mainWindowDisplayInfo;
            Screen.SetResolution(display.width, display.height, FullScreenMode.FullScreenWindow);
        }
#endif
        void Start()
        {
            Time.timeScale = 1;
            SignalAudio.Ensure();
            var audio = SignalAudio.Instance;
            version.text = "v" + Application.version;
            music.value = audio.music.volume;
            effects.value = audio.effects.volume;
            music.onValueChanged.AddListener(v => audio.music.volume = v);
            effects.onValueChanged.AddListener(v => audio.effects.volume = v);
            controls.onClick.AddListener(()=>Show(true));
            back.onClick.AddListener(()=>Show(false));
            play.onClick.AddListener(()=>{
                if (loading) return;
                loading = true;
                SignalAudio.Play(Cue.Select);
                SceneManager.LoadScene("Level01");
            });
            quit.onClick.AddListener(()=>{
                SignalAudio.Play(Cue.Select);
#if UNITY_EDITOR
                UnityEditor.EditorApplication.ExitPlaymode();
#else
                Application.Quit();
#endif
            });
            play.Select();
        }
        void Show(bool show)
        {
            SignalAudio.Play(Cue.Select);
            instructions.SetActive(show);
            home.SetActive(!show);
            (show ? back : controls).Select();
        }
    }
}
