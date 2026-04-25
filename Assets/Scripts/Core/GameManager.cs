using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Platformer2D
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Flow")]
        [SerializeField] private string nextSceneName = string.Empty;
        [SerializeField] private bool autoRestartOnGameOver;
        [SerializeField] private float autoRestartDelay = 2f;

        [Header("Runtime Stats")]
        [SerializeField] private bool trackTimer = true;

        private int collectedCoins;
        private int totalCoins;
        private bool levelWon;
        private bool gameOver;
        private float elapsedTime;
        private float bestTime = -1f;
        private string bestTimeKey = string.Empty;

        public event Action<int, int> CoinsChanged;
        public event Action LevelWon;
        public event Action GameOver;
        public event Action<float, float> TimerChanged;
        public event Action<float> BestTimeChanged;

        public int CollectedCoins => collectedCoins;
        public int TotalCoins => totalCoins;
        public bool IsLevelWon => levelWon;
        public bool IsGameOver => gameOver;
        public float ElapsedTime => elapsedTime;
        public float BestTime => bestTime;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Start()
        {
            Time.timeScale = 1f;
            elapsedTime = 0f;

            bestTimeKey = RuntimeProgress.GetBestTimeKey(RuntimeProgress.SelectedLevel);
            bestTime = PlayerPrefs.GetFloat(bestTimeKey, -1f);
            BestTimeChanged?.Invoke(bestTime);

            RecountCoinsInScene();
            TimerChanged?.Invoke(elapsedTime, bestTime);
        }

        private void Update()
        {
            if (!trackTimer || gameOver || levelWon)
            {
                return;
            }

            elapsedTime += Time.deltaTime;
            TimerChanged?.Invoke(elapsedTime, bestTime);
        }

        public void RecountCoinsInScene()
        {
            collectedCoins = 0;
            totalCoins = FindObjectsOfType<CoinCollectible>().Length;
            CoinsChanged?.Invoke(collectedCoins, totalCoins);
        }

        public void AddCoins(int value)
        {
            if (value <= 0 || gameOver || levelWon)
            {
                return;
            }

            collectedCoins += value;
            CoinsChanged?.Invoke(collectedCoins, totalCoins);
        }

        public void CompleteLevel()
        {
            if (gameOver || levelWon)
            {
                return;
            }

            levelWon = true;

            SaveBestTimeIfNeeded();
            RuntimeProgress.MarkLevelCompleted(RuntimeProgress.SelectedLevel);

            LevelWon?.Invoke();
        }

        public void NotifyGameOver()
        {
            if (gameOver || levelWon)
            {
                return;
            }

            gameOver = true;
            GameOver?.Invoke();

            if (autoRestartOnGameOver)
            {
                Invoke(nameof(RestartLevel), autoRestartDelay);
            }
        }

        public void RestartLevel()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void LoadNextLevel()
        {
            if (string.IsNullOrWhiteSpace(nextSceneName))
            {
                RestartLevel();
                return;
            }

            SceneManager.LoadScene(nextSceneName);
        }

        public void SetNextLevel(string sceneName)
        {
            nextSceneName = sceneName;
        }

        private void SaveBestTimeIfNeeded()
        {
            if (!trackTimer || elapsedTime <= 0f)
            {
                return;
            }

            if (bestTime > 0f && elapsedTime >= bestTime)
            {
                return;
            }

            bestTime = elapsedTime;

            if (!string.IsNullOrEmpty(bestTimeKey))
            {
                PlayerPrefs.SetFloat(bestTimeKey, bestTime);
                PlayerPrefs.Save();
            }

            BestTimeChanged?.Invoke(bestTime);
        }

        public static string FormatTime(float value)
        {
            if (value < 0f)
            {
                return "--:--.--";
            }

            int minutes = Mathf.FloorToInt(value / 60f);
            float seconds = value - (minutes * 60f);
            return string.Format("{0:00}:{1:00.00}", minutes, seconds);
        }
    }
}
