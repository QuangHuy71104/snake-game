using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Platformer2D
{
    public class RuntimeMainMenuOverlay : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text levelInfoLabel;
        [SerializeField] private TMP_Text statusLabel;

        [SerializeField] private Button startButton;
        [SerializeField] private Button level1Button;
        [SerializeField] private Button level2Button;
        [SerializeField] private Button level3Button;
        [SerializeField] private Button resetProgressButton;

        [SerializeField] private PlayerController2D playerController;
        [SerializeField] private GameManager gameManager;
        [SerializeField] private bool openOnStart = true;

        private TMP_Text startButtonLabel;
        private bool menuOpen;

        public void Bind(
            GameObject menuPanel,
            TMP_Text levelInfo,
            TMP_Text status,
            Button start,
            Button level1,
            Button level2,
            Button level3,
            Button reset,
            PlayerController2D controller,
            GameManager manager,
            bool showOnStart)
        {
            panel = menuPanel;
            levelInfoLabel = levelInfo;
            statusLabel = status;
            startButton = start;
            level1Button = level1;
            level2Button = level2;
            level3Button = level3;
            resetProgressButton = reset;
            playerController = controller;
            gameManager = manager;
            openOnStart = showOnStart;
        }

        private void OnEnable()
        {
            if (startButton != null)
            {
                startButton.onClick.AddListener(HandleStartPressed);
                startButtonLabel = startButton.GetComponentInChildren<TMP_Text>(true);
            }

            if (level1Button != null)
            {
                level1Button.onClick.AddListener(() => SelectLevel(1));
            }

            if (level2Button != null)
            {
                level2Button.onClick.AddListener(() => SelectLevel(2));
            }

            if (level3Button != null)
            {
                level3Button.onClick.AddListener(() => SelectLevel(3));
            }

            if (resetProgressButton != null)
            {
                resetProgressButton.onClick.AddListener(ResetProgress);
            }

            RefreshLabels();

            if (openOnStart)
            {
                OpenMenu(isInitialOpen: true);
            }
            else
            {
                CloseMenu(allowGameplay: true);
            }
        }

        private void OnDisable()
        {
            if (startButton != null)
            {
                startButton.onClick.RemoveListener(HandleStartPressed);
            }

            if (level1Button != null)
            {
                level1Button.onClick.RemoveAllListeners();
            }

            if (level2Button != null)
            {
                level2Button.onClick.RemoveAllListeners();
            }

            if (level3Button != null)
            {
                level3Button.onClick.RemoveAllListeners();
            }

            if (resetProgressButton != null)
            {
                resetProgressButton.onClick.RemoveListener(ResetProgress);
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape) && CanToggleMenu())
            {
                if (menuOpen)
                {
                    CloseMenu(allowGameplay: true);
                }
                else
                {
                    OpenMenu(isInitialOpen: false);
                }
            }
        }

        private bool CanToggleMenu()
        {
            return gameManager != null && !gameManager.IsGameOver && !gameManager.IsLevelWon;
        }

        private void HandleStartPressed()
        {
            CloseMenu(allowGameplay: true);
        }

        private void SelectLevel(int level)
        {
            if (!RuntimeProgress.IsLevelUnlocked(level))
            {
                if (statusLabel != null)
                {
                    statusLabel.text = "Level " + level + " is locked.";
                }

                return;
            }

            RuntimeProgress.SetSelectedLevel(level);
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void ResetProgress()
        {
            RuntimeProgress.ClearAllProgress();
            RuntimeProgress.SetSelectedLevel(RuntimeProgress.MinLevel);
            RefreshLabels();

            if (statusLabel != null)
            {
                statusLabel.text = "Progress reset. Starting from level 1.";
            }
        }

        private void RefreshLabels()
        {
            int selected = RuntimeProgress.SelectedLevel;
            int unlocked = RuntimeProgress.GetUnlockedLevel();

            if (levelInfoLabel != null)
            {
                levelInfoLabel.text = "Selected Level: " + selected + "  |  Unlocked: " + unlocked;
            }

            if (statusLabel != null)
            {
                float best = PlayerPrefs.GetFloat(RuntimeProgress.GetBestTimeKey(selected), -1f);
                statusLabel.text = "Best time L" + selected + ": " + GameManager.FormatTime(best);
            }

            SetButtonState(level1Button, RuntimeProgress.IsLevelUnlocked(1));
            SetButtonState(level2Button, RuntimeProgress.IsLevelUnlocked(2));
            SetButtonState(level3Button, RuntimeProgress.IsLevelUnlocked(3));
        }

        private static void SetButtonState(Button button, bool interactable)
        {
            if (button == null)
            {
                return;
            }

            button.interactable = interactable;
        }

        private void OpenMenu(bool isInitialOpen)
        {
            menuOpen = true;
            RefreshLabels();

            if (panel != null)
            {
                panel.SetActive(true);
            }

            if (playerController != null)
            {
                playerController.SetControlEnabled(false);
            }

            if (startButtonLabel != null)
            {
                startButtonLabel.text = isInitialOpen ? "Start" : "Resume";
            }

            Time.timeScale = 0f;
        }

        private void CloseMenu(bool allowGameplay)
        {
            menuOpen = false;

            if (panel != null)
            {
                panel.SetActive(false);
            }

            if (!allowGameplay)
            {
                return;
            }

            if (gameManager != null && (gameManager.IsGameOver || gameManager.IsLevelWon))
            {
                return;
            }

            Time.timeScale = 1f;

            if (playerController != null)
            {
                playerController.SetControlEnabled(true);
            }
        }
    }
}
