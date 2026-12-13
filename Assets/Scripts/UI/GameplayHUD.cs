using LostInSpace.Core;
using UnityEngine;
using UnityEngine.UI;
namespace LostInSpace.UI
{
    public sealed class GameplayHUD : MonoBehaviour
    {
        [SerializeField] private GameplaySession session;
        [SerializeField] private Text livesLabel;
        [SerializeField] private Text scoreLabel;
        [SerializeField] private Text cellsLabel;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private Text finalScoreLabel;
        [SerializeField] private Button retryButton;
        public string LivesText => livesLabel.text;
        public string ScoreText => scoreLabel.text;
        public string CellsText => cellsLabel.text;
        public bool GameOverVisible => gameOverPanel.activeSelf;
        private void OnEnable()
        {
            if (session == null) return;
            session.Player.LivesChanged += UpdateLives;
            session.Changed += RefreshScore;
            session.GameOver += ShowGameOver;
            retryButton.onClick.AddListener(session.Restart);
        }
        private void Start()
        {
            if (session == null) return;
            UpdateLives(session.Player.Lives, session.Player.MaximumLives);
            if (session.Level > 0)
            {
                var menu = Instantiate(retryButton, gameOverPanel.transform);
                menu.name = "Main Menu";
                var rect = (RectTransform)menu.transform;
                rect.anchorMin = new Vector2(.32f,.12f);
                rect.anchorMax = new Vector2(.68f,.24f);
                menu.GetComponentInChildren<Text>().text = "Menu principal";
                menu.onClick = new Button.ButtonClickedEvent();
                menu.onClick.AddListener(session.ReturnToMenu);
            }
            RefreshScore();
            gameOverPanel.SetActive(session.IsGameOver);
        }
        private void UpdateLives(int lives, int maximum) { livesLabel.text = "VIDAS  " + lives + " / " + maximum; }
        private void RefreshScore()
        {
            scoreLabel.text = "PONTOS  " + session.Progress.Score.ToString("D4");
            cellsLabel.text = "CÉLULAS  " + session.Progress.Collected + " / " + session.TotalCells;
        }
        private void ShowGameOver()
        {
            finalScoreLabel.text = "GAME OVER\n\nPontuação final: " + session.Progress.Score;
            if (session.Won)
            {
                finalScoreLabel.fontSize = 44;
                finalScoreLabel.text = "MISSÃO CONCLUÍDA\n3 de 3 fases concluídas\nOrion recuperou os três componentes e reparou a nave.\nPontuação final: " + session.Progress.Score;
                retryButton.GetComponentInChildren<Text>().text = "Jogar novamente";
            }
            gameOverPanel.SetActive(true);
            retryButton.Select();
        }
        private void OnDisable()
        {
            if (session == null) return;
            session.Player.LivesChanged -= UpdateLives;
            session.Changed -= RefreshScore;
            session.GameOver -= ShowGameOver;
            retryButton.onClick.RemoveListener(session.Restart);
        }
    }
}
