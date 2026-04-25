using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Platformer2D
{
    public class HUDController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private PlayerLife playerLife;

        [Header("Labels")]
        [SerializeField] private TMP_Text coinsLabel;
        [SerializeField] private TMP_Text livesLabel;
        [SerializeField] private TMP_Text hintLabel;
        [SerializeField] private TMP_Text timerLabel;
        [SerializeField] private TMP_Text bestTimeLabel;

        [Header("Panels")]
        [SerializeField] private GameObject winPanel;
        [SerializeField] private GameObject losePanel;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button nextLevelButton;

        private void Awake()
        {
            if (gameManager == null)
            {
                gameManager = GameManager.Instance;
            }

            if (playerLife == null)
            {
                playerLife = FindObjectOfType<PlayerLife>();
            }
        }

        public void Bind(
            GameManager manager,
            PlayerLife life,
            TMP_Text coins,
            TMP_Text lives,
            TMP_Text hint,
            TMP_Text timer,
            TMP_Text bestTime,
            GameObject win,
            GameObject lose,
            Button restart,
            Button nextLevel)
        {
            gameManager = manager;
            playerLife = life;
            coinsLabel = coins;
            livesLabel = lives;
            hintLabel = hint;
            timerLabel = timer;
            bestTimeLabel = bestTime;
            winPanel = win;
            losePanel = lose;
            restartButton = restart;
            nextLevelButton = nextLevel;
        }

        private void OnEnable()
        {
            if (gameManager == null)
            {
                gameManager = GameManager.Instance;
            }

            if (gameManager != null)
            {
                gameManager.CoinsChanged += UpdateCoinsLabel;
                gameManager.LevelWon += ShowWin;
                gameManager.GameOver += ShowLose;
                gameManager.TimerChanged += UpdateTimer;
                gameManager.BestTimeChanged += UpdateBestTime;
            }

            if (playerLife == null)
            {
                playerLife = FindObjectOfType<PlayerLife>();
            }

            if (playerLife != null)
            {
                playerLife.LivesChanged += UpdateLivesLabel;
                UpdateLivesLabel(playerLife.CurrentLives, playerLife.MaxLives);
            }

            if (restartButton != null)
            {
                restartButton.onClick.AddListener(Restart);
            }

            if (nextLevelButton != null)
            {
                nextLevelButton.onClick.AddListener(NextLevel);
            }

            if (winPanel != null)
            {
                winPanel.SetActive(false);
            }

            if (losePanel != null)
            {
                losePanel.SetActive(false);
            }

            if (gameManager != null)
            {
                UpdateCoinsLabel(gameManager.CollectedCoins, gameManager.TotalCoins);
                UpdateTimer(gameManager.ElapsedTime, gameManager.BestTime);
                UpdateBestTime(gameManager.BestTime);
            }
        }

        private void OnDisable()
        {
            if (gameManager != null)
            {
                gameManager.CoinsChanged -= UpdateCoinsLabel;
                gameManager.LevelWon -= ShowWin;
                gameManager.GameOver -= ShowLose;
                gameManager.TimerChanged -= UpdateTimer;
                gameManager.BestTimeChanged -= UpdateBestTime;
            }

            if (playerLife != null)
            {
                playerLife.LivesChanged -= UpdateLivesLabel;
            }

            if (restartButton != null)
            {
                restartButton.onClick.RemoveListener(Restart);
            }

            if (nextLevelButton != null)
            {
                nextLevelButton.onClick.RemoveListener(NextLevel);
            }
        }

        private void UpdateCoinsLabel(int collected, int total)
        {
            if (coinsLabel != null)
            {
                coinsLabel.text = "Coins: " + collected + "/" + total;
            }
        }

        private void UpdateLivesLabel(int current, int max)
        {
            if (livesLabel != null)
            {
                livesLabel.text = "Lives: " + current + "/" + max;
            }
        }

        private void UpdateTimer(float elapsed, float best)
        {
            if (timerLabel != null)
            {
                timerLabel.text = "Time: " + GameManager.FormatTime(elapsed);
            }

            if (bestTimeLabel != null)
            {
                bestTimeLabel.text = "Best: " + GameManager.FormatTime(best);
            }
        }

        private void UpdateBestTime(float best)
        {
            if (bestTimeLabel != null)
            {
                bestTimeLabel.text = "Best: " + GameManager.FormatTime(best);
            }
        }

        private void ShowWin()
        {
            if (hintLabel != null)
            {
                hintLabel.text = "Level clear - time " + GameManager.FormatTime(gameManager != null ? gameManager.ElapsedTime : 0f);
            }

            if (winPanel != null)
            {
                winPanel.SetActive(true);
            }

            Time.timeScale = 0f;
        }

        private void ShowLose()
        {
            if (hintLabel != null)
            {
                hintLabel.text = "Try again";
            }

            if (losePanel != null)
            {
                losePanel.SetActive(true);
            }

            Time.timeScale = 0f;
        }

        private void Restart()
        {
            Time.timeScale = 1f;
            gameManager?.RestartLevel();
        }

        private void NextLevel()
        {
            Time.timeScale = 1f;
            int nextLevel = Mathf.Clamp(RuntimeProgress.SelectedLevel + 1, RuntimeProgress.MinLevel, RuntimeProgress.MaxLevel);
            RuntimeProgress.SetSelectedLevel(nextLevel);
            gameManager?.RestartLevel();
        }
    }
}
