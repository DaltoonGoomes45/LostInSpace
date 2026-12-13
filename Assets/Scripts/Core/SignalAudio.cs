using UnityEngine;
namespace LostInSpace.Core
{
    public enum Cue { Jump, Cell, Hurt, Fall, Shot, Beacon, Module, Defeat, Victory, Select }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed class SignalAudio : MonoBehaviour
    {
        public AudioSource music, effects;
        public AudioClip[] clips;
        public static SignalAudio Instance { get; private set; }
        readonly float[] next = new float[10];
        public event System.Action<Cue> Played;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetInstance() => Instance = null;
        public static void Ensure()
        {
            if (!Instance) Instantiate(Resources.Load<SignalAudio>("SignalAudio"));
        }
        void Awake()
        {
            if (Instance && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            foreach (var clip in clips) clip.LoadAudioData();
            music.Play();
        }
        void OnDestroy() { if (Instance == this) Instance = null; }
        public static void Play(Cue cue)
        {
            var audio = Instance;
            int index = (int)cue;
            if (!audio || Time.unscaledTime < audio.next[index]) return;
            audio.next[index] = Time.unscaledTime + .075f;
            audio.effects.PlayOneShot(audio.clips[index]);
            audio.Played?.Invoke(cue);
        }
    }
}
