using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using LostInSpace.Player;

namespace LostInSpace.Core
{
    // RunProgress tracks the score and collected cells for the current run.
    public sealed class RunProgress
    {
        private readonly HashSet<string> collected = new HashSet<string>();
        public int Score { get; private set; }
        internal void Begin(int score) => Score = score;
        public int Collected => collected.Count;
        public bool Contains(string id) => collected.Contains(id);
        public bool Collect(string id, int points)
        {
            if (string.IsNullOrEmpty(id) || !collected.Add(id)) return false;
            Score = (int)Math.Min(int.MaxValue, (long)Score + Math.Max(0, points));
            return true;
        }
    }

    [DefaultExecutionOrder(-100)]
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed class GameplaySession : MonoBehaviour
    {
        [SerializeField] private OrionHealth player;
        [SerializeField, Min(0)] private int totalCells = 10;
        [SerializeField] private int level;
        public int Level => level;
        public bool Won { get; private set; }
        public bool Finished { get; private set; }
        private static int bank, destination;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetCampaign() { bank = destination = 0; }
        void Awake()
        {
            if (level != destination || level <= 1) ResetCampaign();
            Progress.Begin(bank);
            SignalAudio.Ensure();
        }
        public void Complete()
        {
            if (level == 0 || Finished || IsGameOver || player.IsDead) return;
            Finished = true;
            SignalAudio.Play(Cue.Module);
            if (level == 3) { Won = true; EndRun(); return; }
            bank = Progress.Score;
            destination = level + 1;
            player.enabled = false;
            player.GetComponent<OrionController>().enabled = false;
            SceneManager.LoadScene("Level0" + destination);
        }
        public RunProgress Progress { get; private set; } = new RunProgress();
        public OrionHealth Player => player;
        public int TotalCells => totalCells;
        public bool IsGameOver { get; private set; }
        public event Action Changed;
        public event Action GameOver;
        private bool restarting;
        private float previousTimeScale;
        private void OnEnable() { if (player != null) player.Died += EndRun; }
        public bool Collect(string id, int points)
        {
            if (Finished || IsGameOver || !Progress.Collect(id, points)) return false;
            SignalAudio.Play(Cue.Cell);
            Changed?.Invoke();
            return true;
        }
        private void EndRun()
        {
            if (IsGameOver) return;
            IsGameOver = true;
            var movement = player.GetComponent<OrionController>();
            movement.ResetMovementState();
            movement.enabled = false;
            player.GetComponent<OrionInput>().enabled = false;
            player.GetComponent<OrionRespawn>().enabled = false;
            player.GetComponent<Rigidbody2D>().simulated = false;
            previousTimeScale = Time.timeScale;
            Time.timeScale = 0;
            SignalAudio.Play(Won ? Cue.Victory : Cue.Defeat);
            GameOver?.Invoke();
        }
        public void ReturnToMenu()
        {
            if (!IsGameOver || restarting) return;
            restarting = true;
            ResetCampaign();
            Time.timeScale = previousTimeScale;
            SignalAudio.Play(Cue.Select);
            SceneManager.LoadScene("MainMenu");
        }
        public void Restart()
        {
            if (!IsGameOver || restarting) return;
            restarting = true;
            Time.timeScale = previousTimeScale;
            // Scene path also works in the Editor; the builder registers it for standalone builds.
            SignalAudio.Play(Cue.Select);
            if (Won) ResetCampaign();
            SceneManager.LoadScene(Won ? "Level01" : gameObject.scene.path);
        }
        private void OnDisable()
        {
            if (player != null) player.Died -= EndRun;
            if (IsGameOver) Time.timeScale = previousTimeScale;
        }
    }
}
