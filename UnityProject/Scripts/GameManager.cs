using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

namespace CosmicSurvivors
{
    public enum GameState
    {
        Menu,
        Playing,
        Paused,
        GameOver
    }

    public class GameManager : MonoBehaviour
    {
        // Singleton
        private static GameManager _instance;
        public static GameManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<GameManager>();
                    if (_instance == null)
                    {
                        GameObject go = new GameObject("GameManager");
                        _instance = go.AddComponent<GameManager>();
                    }
                }
                return _instance;
            }
        }

        [Header("Game State")]
        [SerializeField] private GameState currentState = GameState.Menu;
        [SerializeField] private float gameTime = 0f;
        [SerializeField] private bool isPaused = false;

        [Header("Player Stats")]
        [SerializeField] private int totalEnemiesKilled = 0;
        [SerializeField] private int totalCoinsCollected = 0;
        [SerializeField] private float longestSurvivalTime = 0f;
        [SerializeField] private int currentWave = 1;

        [Header("Meta Progression")]
        [SerializeField] private int metaCurrency = 0;
        [SerializeField] private int totalMetaCurrency = 0;

        [Header("References")]
        private PlayerController player;
        private EnemySpawner enemySpawner;
        private UpgradeSystem upgradeSystem;

        [Header("Daily Challenge")]
        [SerializeField] private bool isDailyChallenge = false;
        [SerializeField] private int dailySeed = 0;
        [SerializeField] private float dailyBestScore = 0f;

        void Awake()
        {
            // Singleton pattern
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);

            LoadGameData();
        }

        void Start()
        {
            // Find references
            player = FindObjectOfType<PlayerController>();
            enemySpawner = FindObjectOfType<EnemySpawner>();
            upgradeSystem = FindObjectOfType<UpgradeSystem>();

            // Initialize daily challenge
            InitializeDailyChallenge();
        }

        void Update()
        {
            if (currentState == GameState.Playing)
            {
                gameTime += Time.deltaTime;
            }

            // Pause handling
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
        }

        public void StartGame()
        {
            currentState = GameState.Playing;
            gameTime = 0f;
            totalEnemiesKilled = 0;
            totalCoinsCollected = 0;
            currentWave = 1;

            // Reset player and spawner
            if (player != null)
            {
                player.gameObject.SetActive(true);
            }

            if (enemySpawner != null)
            {
                enemySpawner.StartSpawning();
            }

            UIManager.Instance?.OnGameStart();
        }

        public void PauseGame()
        {
            if (currentState != GameState.Playing) return;

            isPaused = true;
            currentState = GameState.Paused;
            Time.timeScale = 0f;

            UIManager.Instance?.ShowPauseMenu();
        }

        public void ResumeGame()
        {
            if (currentState != GameState.Paused) return;

            isPaused = false;
            currentState = GameState.Playing;
            Time.timeScale = 1f;

            UIManager.Instance?.HidePauseMenu();
        }

        public void TogglePause()
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }

        public void OnGameOver(int enemiesKilled, float survivalTime)
        {
            currentState = GameState.GameOver;

            // Update stats
            totalEnemiesKilled = enemiesKilled;
            longestSurvivalTime = Mathf.Max(longestSurvivalTime, survivalTime);

            // Calculate meta currency earned
            int earnedCurrency = CalculateMetaCurrency(enemiesKilled, survivalTime);
            metaCurrency += earnedCurrency;
            totalMetaCurrency += earnedCurrency;

            // Stop spawning
            if (enemySpawner != null)
            {
                enemySpawner.StopSpawning();
            }

            // Save game data
            SaveGameData();

            // Show game over UI
            UIManager.Instance?.ShowGameOver(enemiesKilled, survivalTime, earnedCurrency);
        }

        int CalculateMetaCurrency(int enemies, float time)
        {
            // Base currency from enemies
            int currency = enemies * 1;

            // Bonus for survival time (1 per 10 seconds)
            currency += Mathf.FloorToInt(time / 10f);

            // Wave bonus
            currency += currentWave * 5;

            // Daily challenge bonus
            if (isDailyChallenge)
            {
                currency *= 2;
            }

            return currency;
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void ReturnToMenu()
        {
            Time.timeScale = 1f;
            currentState = GameState.Menu;
            SceneManager.LoadScene("MainMenu");
        }

        public void OnEnemyKilled(Enemy enemy)
        {
            totalEnemiesKilled++;

            // Add coins
            totalCoinsCollected += enemy.GetCoinValue();

            // Notify UI
            UIManager.Instance?.UpdateKillCount(totalEnemiesKilled);
        }

        public void OnCoinCollected(int value)
        {
            totalCoinsCollected += value;
            UIManager.Instance?.UpdateCoinCount(totalCoinsCollected);
        }

        public void OnWaveComplete(int waveNumber)
        {
            currentWave = waveNumber;
            UIManager.Instance?.ShowWaveComplete(waveNumber);
        }

        void InitializeDailyChallenge()
        {
            // Generate daily seed based on date
            System.DateTime today = System.DateTime.Now;
            dailySeed = today.Year * 10000 + today.Month * 100 + today.Day;

            // Use seed for consistent daily challenge
            if (isDailyChallenge)
            {
                Random.InitState(dailySeed);
            }
        }

        void SaveGameData()
        {
            PlayerPrefs.SetInt("MetaCurrency", metaCurrency);
            PlayerPrefs.SetInt("TotalMetaCurrency", totalMetaCurrency);
            PlayerPrefs.SetFloat("LongestSurvival", longestSurvivalTime);
            PlayerPrefs.SetInt("TotalEnemiesKilled", totalEnemiesKilled);
            PlayerPrefs.SetFloat("DailyBestScore", dailyBestScore);
            PlayerPrefs.Save();
        }

        void LoadGameData()
        {
            metaCurrency = PlayerPrefs.GetInt("MetaCurrency", 0);
            totalMetaCurrency = PlayerPrefs.GetInt("TotalMetaCurrency", 0);
            longestSurvivalTime = PlayerPrefs.GetFloat("LongestSurvival", 0f);
            totalEnemiesKilled = PlayerPrefs.GetInt("TotalEnemiesKilled", 0);
            dailyBestScore = PlayerPrefs.GetFloat("DailyBestScore", 0f);
        }

        // Public getters
        public GameState GetGameState() => currentState;
        public float GetGameTime() => gameTime;
        public int GetEnemiesKilled() => totalEnemiesKilled;
        public int GetCoinsCollected() => totalCoinsCollected;
        public int GetMetaCurrency() => metaCurrency;
        public float GetDifficultyMultiplier() => 1f + (gameTime / 60f) * 0.5f;
        public bool SpendMetaCurrency(int amount)
        {
            if (metaCurrency >= amount)
            {
                metaCurrency -= amount;
                SaveGameData();
                return true;
            }
            return false;
        }
    }
}