using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

namespace CosmicSurvivors
{
    public class UIManager : MonoBehaviour
    {
        private static UIManager _instance;
        public static UIManager Instance => _instance;

        [Header("HUD")]
        [SerializeField] private TextMeshProUGUI healthText;
        [SerializeField] private Slider healthBar;
        [SerializeField] private TextMeshProUGUI killCountText;
        [SerializeField] private TextMeshProUGUI coinCountText;
        [SerializeField] private TextMeshProUGUI timerText;
        [SerializeField] private TextMeshProUGUI waveText;

        [Header("Ability Buttons")]
        [SerializeField] private Button dashButton;
        [SerializeField] private Button bombButton;
        [SerializeField] private Button specialButton;
        [SerializeField] private Image dashCooldownImage;
        [SerializeField] private Image bombCooldownImage;
        [SerializeField] private Image specialCooldownImage;

        [Header("Menus")]
        [SerializeField] private GameObject pauseMenu;
        [SerializeField] private GameObject gameOverMenu;
        [SerializeField] private GameObject mainMenu;

        [Header("Game Over Stats")]
        [SerializeField] private TextMeshProUGUI finalTimeText;
        [SerializeField] private TextMeshProUGUI finalKillsText;
        [SerializeField] private TextMeshProUGUI finalCoinsText;
        [SerializeField] private TextMeshProUGUI metaCurrencyEarnedText;

        [Header("Warnings")]
        [SerializeField] private GameObject bossWarning;
        [SerializeField] private GameObject swarmWarning;
        [SerializeField] private float warningDuration = 2f;

        private PlayerController player;

        void Awake()
        {
            _instance = this;
        }

        void Start()
        {
            player = FindObjectOfType<PlayerController>();

            // Setup ability buttons
            if (dashButton != null)
                dashButton.onClick.AddListener(() => player?.UseDash());

            if (bombButton != null)
                bombButton.onClick.AddListener(() => player?.UseBomb());

            if (specialButton != null)
                specialButton.onClick.AddListener(() => player?.UseSpecial());

            // Hide menus
            HideAllMenus();
        }

        void Update()
        {
            if (player != null)
            {
                // Update cooldown visuals
                UpdateCooldownUI();
            }

            // Update timer
            UpdateTimer();
        }

        void UpdateCooldownUI()
        {
            if (dashCooldownImage != null)
                dashCooldownImage.fillAmount = player.GetDashCooldownPercent();

            if (bombCooldownImage != null)
                bombCooldownImage.fillAmount = player.GetBombCooldownPercent();

            if (specialCooldownImage != null)
                specialCooldownImage.fillAmount = player.GetSpecialCooldownPercent();
        }

        void UpdateTimer()
        {
            if (timerText != null && GameManager.Instance != null)
            {
                float time = GameManager.Instance.GetGameTime();
                int minutes = Mathf.FloorToInt(time / 60f);
                int seconds = Mathf.FloorToInt(time % 60f);
                timerText.text = $"{minutes:00}:{seconds:00}";
            }
        }

        public void UpdateHealth(float normalizedHealth)
        {
            if (healthBar != null)
                healthBar.value = normalizedHealth;

            if (healthText != null)
                healthText.text = $"{Mathf.RoundToInt(normalizedHealth * 100)}%";
        }

        public void UpdateKillCount(int kills)
        {
            if (killCountText != null)
                killCountText.text = $"Kills: {kills}";
        }

        public void UpdateCoinCount(int coins)
        {
            if (coinCountText != null)
                coinCountText.text = $"Coins: {coins}";
        }

        public void ShowWaveComplete(int waveNumber)
        {
            if (waveText != null)
            {
                waveText.text = $"Wave {waveNumber} Complete!";
                StartCoroutine(ShowTextForDuration(waveText.gameObject, 3f));
            }
        }

        public void ShowBossWarning()
        {
            if (bossWarning != null)
            {
                StartCoroutine(ShowWarningForDuration(bossWarning));
            }
        }

        public void ShowSwarmWarning()
        {
            if (swarmWarning != null)
            {
                StartCoroutine(ShowWarningForDuration(swarmWarning));
            }
        }

        IEnumerator ShowWarningForDuration(GameObject warning)
        {
            warning.SetActive(true);
            yield return new WaitForSeconds(warningDuration);
            warning.SetActive(false);
        }

        IEnumerator ShowTextForDuration(GameObject textObj, float duration)
        {
            textObj.SetActive(true);
            yield return new WaitForSeconds(duration);
            textObj.SetActive(false);
        }

        public void OnGameStart()
        {
            HideAllMenus();
        }

        public void ShowPauseMenu()
        {
            if (pauseMenu != null)
                pauseMenu.SetActive(true);
        }

        public void HidePauseMenu()
        {
            if (pauseMenu != null)
                pauseMenu.SetActive(false);
        }

        public void ShowGameOver(int kills, float time, int metaCurrency)
        {
            if (gameOverMenu != null)
            {
                gameOverMenu.SetActive(true);

                if (finalTimeText != null)
                {
                    int minutes = Mathf.FloorToInt(time / 60f);
                    int seconds = Mathf.FloorToInt(time % 60f);
                    finalTimeText.text = $"Time: {minutes:00}:{seconds:00}";
                }

                if (finalKillsText != null)
                    finalKillsText.text = $"Kills: {kills}";

                if (finalCoinsText != null)
                    finalCoinsText.text = $"Coins: {GameManager.Instance.GetCoinsCollected()}";

                if (metaCurrencyEarnedText != null)
                    metaCurrencyEarnedText.text = $"Crystals Earned: {metaCurrency}";
            }
        }

        void HideAllMenus()
        {
            if (pauseMenu != null) pauseMenu.SetActive(false);
            if (gameOverMenu != null) gameOverMenu.SetActive(false);
            if (mainMenu != null) mainMenu.SetActive(false);
            if (bossWarning != null) bossWarning.SetActive(false);
            if (swarmWarning != null) swarmWarning.SetActive(false);
        }

        // Button callbacks
        public void OnRestartButton()
        {
            GameManager.Instance?.RestartGame();
        }

        public void OnMainMenuButton()
        {
            GameManager.Instance?.ReturnToMenu();
        }

        public void OnResumeButton()
        {
            GameManager.Instance?.ResumeGame();
        }
    }
}