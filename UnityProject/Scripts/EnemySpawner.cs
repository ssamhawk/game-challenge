using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CosmicSurvivors
{
    [System.Serializable]
    public class Wave
    {
        public string name;
        public GameObject[] enemyPrefabs;
        public int enemyCount;
        public float spawnDelay;
        public float startTime;
        public bool isBossWave;
    }

    [System.Serializable]
    public class SpawnZone
    {
        public string zoneName;
        public Color zoneColor;
        public Vector2 center;
        public float radius;
        public float enemyMultiplier = 1f; // More enemies in danger zones
        public float rewardMultiplier = 1f; // Better rewards in danger zones
    }

    public class EnemySpawner : MonoBehaviour
    {
        [Header("Spawning")]
        [SerializeField] private Wave[] waves;
        [SerializeField] private float spawnRadius = 10f;
        [SerializeField] private Transform player;
        [SerializeField] private float minSpawnDistance = 3f;

        [Header("Tactical Zones")]
        [SerializeField] private SpawnZone[] spawnZones;
        [SerializeField] private GameObject zoneIndicatorPrefab;
        private Dictionary<string, GameObject> zoneIndicators = new Dictionary<string, GameObject>();

        [Header("Difficulty")]
        [SerializeField] private float difficultyIncreaseRate = 0.1f;
        [SerializeField] private float difficultyIncreaseInterval = 30f;
        private float currentDifficulty = 1f;
        private float nextDifficultyIncrease;

        [Header("Boss Spawning")]
        [SerializeField] private GameObject[] bossPrefabs;
        [SerializeField] private float bossSpawnInterval = 60f;
        private float nextBossSpawn;

        [Header("Special Events")]
        [SerializeField] private bool enableSwarmEvents = true;
        [SerializeField] private float swarmEventChance = 0.05f;
        [SerializeField] private int swarmSize = 30;

        private int currentWaveIndex = 0;
        private float gameStartTime;
        private List<GameObject> activeEnemies = new List<GameObject>();
        private Coroutine spawnCoroutine;

        void Start()
        {
            if (player == null)
            {
                player = GameObject.FindGameObjectWithTag("Player")?.transform;
            }

            gameStartTime = Time.time;
            nextDifficultyIncrease = Time.time + difficultyIncreaseInterval;
            nextBossSpawn = Time.time + bossSpawnInterval;

            // Initialize spawn zones
            InitializeZones();

            // Start spawning
            StartSpawning();
        }

        void Update()
        {
            // Increase difficulty over time
            if (Time.time >= nextDifficultyIncrease)
            {
                currentDifficulty += difficultyIncreaseRate;
                nextDifficultyIncrease = Time.time + difficultyIncreaseInterval;
                Debug.Log($"Difficulty increased to {currentDifficulty}");
            }

            // Check for boss spawn
            if (Time.time >= nextBossSpawn)
            {
                SpawnBoss();
                nextBossSpawn = Time.time + bossSpawnInterval;
            }

            // Random swarm events
            if (enableSwarmEvents && Random.value < swarmEventChance * Time.deltaTime)
            {
                StartCoroutine(SwarmEvent());
            }

            // Update zone effects
            UpdateZoneEffects();
        }

        void InitializeZones()
        {
            if (spawnZones == null || spawnZones.Length == 0)
            {
                // Create default zones if none specified
                spawnZones = new SpawnZone[]
                {
                    new SpawnZone {
                        zoneName = "Danger Zone",
                        zoneColor = new Color(1f, 0f, 0f, 0.3f),
                        center = new Vector2(5f, 5f),
                        radius = 3f,
                        enemyMultiplier = 2f,
                        rewardMultiplier = 2f
                    },
                    new SpawnZone {
                        zoneName = "Safe Zone",
                        zoneColor = new Color(0f, 1f, 0f, 0.3f),
                        center = new Vector2(-5f, -5f),
                        radius = 3f,
                        enemyMultiplier = 0.5f,
                        rewardMultiplier = 0.5f
                    },
                    new SpawnZone {
                        zoneName = "Power Zone",
                        zoneColor = new Color(1f, 1f, 0f, 0.3f),
                        center = new Vector2(0f, 7f),
                        radius = 2f,
                        enemyMultiplier = 1f,
                        rewardMultiplier = 3f
                    }
                };
            }

            // Create visual indicators for zones
            foreach (var zone in spawnZones)
            {
                CreateZoneIndicator(zone);
            }
        }

        void CreateZoneIndicator(SpawnZone zone)
        {
            GameObject indicator = new GameObject($"Zone_{zone.zoneName}");
            indicator.transform.position = zone.center;

            // Add circle renderer for zone visualization
            LineRenderer lr = indicator.AddComponent<LineRenderer>();
            lr.startWidth = 0.1f;
            lr.endWidth = 0.1f;
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = zone.zoneColor;
            lr.endColor = zone.zoneColor;

            // Draw circle
            int segments = 50;
            lr.positionCount = segments + 1;
            for (int i = 0; i <= segments; i++)
            {
                float angle = i * 2f * Mathf.PI / segments;
                Vector3 pos = new Vector3(
                    zone.center.x + Mathf.Cos(angle) * zone.radius,
                    zone.center.y + Mathf.Sin(angle) * zone.radius,
                    0f
                );
                lr.SetPosition(i, pos);
            }

            zoneIndicators[zone.zoneName] = indicator;
        }

        void UpdateZoneEffects()
        {
            if (player == null) return;

            foreach (var zone in spawnZones)
            {
                float distance = Vector2.Distance(player.position, zone.center);
                if (distance <= zone.radius)
                {
                    ApplyZoneEffect(zone);
                }
            }
        }

        void ApplyZoneEffect(SpawnZone zone)
        {
            switch (zone.zoneName)
            {
                case "Safe Zone":
                    // Heal player slowly
                    PlayerController pc = player.GetComponent<PlayerController>();
                    pc?.Heal(5f * Time.deltaTime);
                    break;

                case "Power Zone":
                    // Temporary damage boost (handled in PlayerController)
                    // Set a flag or buff
                    break;

                case "Danger Zone":
                    // More enemies spawn here (handled in spawn logic)
                    break;
            }
        }

        public void StartSpawning()
        {
            if (spawnCoroutine != null)
            {
                StopCoroutine(spawnCoroutine);
            }
            spawnCoroutine = StartCoroutine(SpawnWaves());
        }

        IEnumerator SpawnWaves()
        {
            while (true)
            {
                // Check which wave should be active
                float currentTime = Time.time - gameStartTime;

                for (int i = currentWaveIndex; i < waves.Length; i++)
                {
                    if (currentTime >= waves[i].startTime)
                    {
                        currentWaveIndex = i;
                        yield return StartCoroutine(SpawnWave(waves[i]));
                    }
                }

                // If all waves complete, loop with increased difficulty
                if (currentWaveIndex >= waves.Length - 1)
                {
                    currentWaveIndex = 0;
                    currentDifficulty += 0.5f;
                }

                yield return new WaitForSeconds(1f);
            }
        }

        IEnumerator SpawnWave(Wave wave)
        {
            Debug.Log($"Starting wave: {wave.name}");

            int enemiesToSpawn = Mathf.RoundToInt(wave.enemyCount * currentDifficulty);

            for (int i = 0; i < enemiesToSpawn; i++)
            {
                SpawnEnemy(wave.enemyPrefabs[Random.Range(0, wave.enemyPrefabs.Length)]);
                yield return new WaitForSeconds(wave.spawnDelay);
            }
        }

        void SpawnEnemy(GameObject enemyPrefab, bool isBoss = false)
        {
            if (player == null || enemyPrefab == null) return;

            Vector2 spawnPosition = GetSpawnPosition();
            GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);

            // Apply zone multipliers
            SpawnZone currentZone = GetZoneAtPosition(spawnPosition);
            if (currentZone != null)
            {
                Enemy enemyScript = enemy.GetComponent<Enemy>();
                if (enemyScript != null)
                {
                    enemyScript.SetDifficulty(currentDifficulty * currentZone.enemyMultiplier);
                }
            }

            // Setup boss
            if (isBoss)
            {
                enemy.GetComponent<Enemy>()?.SetAsBoss();
            }

            activeEnemies.Add(enemy);
        }

        Vector2 GetSpawnPosition()
        {
            Vector2 spawnPos;
            int attempts = 0;

            do
            {
                // Random angle
                float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;

                // Random distance from player
                float distance = Random.Range(minSpawnDistance, spawnRadius);

                spawnPos = (Vector2)player.position + new Vector2(
                    Mathf.Cos(angle) * distance,
                    Mathf.Sin(angle) * distance
                );

                attempts++;
            }
            while (attempts < 10 && Physics2D.OverlapCircle(spawnPos, 0.5f) != null);

            return spawnPos;
        }

        SpawnZone GetZoneAtPosition(Vector2 position)
        {
            foreach (var zone in spawnZones)
            {
                if (Vector2.Distance(position, zone.center) <= zone.radius)
                {
                    return zone;
                }
            }
            return null;
        }

        void SpawnBoss()
        {
            if (bossPrefabs.Length == 0) return;

            GameObject bossPrefab = bossPrefabs[Random.Range(0, bossPrefabs.Length)];
            SpawnEnemy(bossPrefab, true);

            // Boss announcement
            UIManager.Instance?.ShowBossWarning();
        }

        IEnumerator SwarmEvent()
        {
            Debug.Log("SWARM EVENT!");
            UIManager.Instance?.ShowSwarmWarning();

            yield return new WaitForSeconds(2f);

            // Spawn many weak enemies at once
            for (int i = 0; i < swarmSize; i++)
            {
                if (waves.Length > 0 && waves[0].enemyPrefabs.Length > 0)
                {
                    SpawnEnemy(waves[0].enemyPrefabs[0]);
                }
                yield return new WaitForSeconds(0.1f);
            }
        }

        public void ClearAllEnemies()
        {
            foreach (var enemy in activeEnemies)
            {
                if (enemy != null)
                {
                    Destroy(enemy);
                }
            }
            activeEnemies.Clear();
        }

        public void StopSpawning()
        {
            if (spawnCoroutine != null)
            {
                StopCoroutine(spawnCoroutine);
                spawnCoroutine = null;
            }
        }

        public int GetActiveEnemyCount() => activeEnemies.Count;
        public float GetCurrentDifficulty() => currentDifficulty;

        void OnDrawGizmos()
        {
            // Draw spawn radius
            if (player != null)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(player.position, spawnRadius);

                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(player.position, minSpawnDistance);
            }

            // Draw spawn zones
            if (spawnZones != null)
            {
                foreach (var zone in spawnZones)
                {
                    Gizmos.color = zone.zoneColor;
                    Gizmos.DrawWireSphere(zone.center, zone.radius);
                }
            }
        }
    }
}