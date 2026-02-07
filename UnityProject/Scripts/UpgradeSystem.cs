using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace CosmicSurvivors
{
    public enum UpgradeType
    {
        // Offensive
        Damage,
        AttackSpeed,
        ProjectileCount,
        CriticalChance,
        PiercingShots,
        ExplosiveShots,
        ChainLightning,
        Burn,
        Freeze,
        Poison,

        // Defensive
        Health,
        HealthRegen,
        Armor,
        DodgeChance,
        Shield,
        Lifesteal,
        Thorns,
        Invincibility,

        // Utility
        MoveSpeed,
        PickupRange,
        ExperienceGain,
        CoinGain,
        LuckBoost,
        CooldownReduction,

        // Special
        DashUpgrade,
        BombUpgrade,
        SpecialUpgrade
    }

    public enum UpgradeRarity
    {
        Common,
        Rare,
        Epic,
        Legendary
    }

    [System.Serializable]
    public class UpgradeData
    {
        public string name;
        public string description;
        public Sprite icon;
        public UpgradeType type;
        public UpgradeRarity rarity;
        public float value;
        public int maxLevel = 5;
        public int currentLevel = 0;
        public float[] levelValues; // Value at each level
        public UpgradeType[] synergyWith; // Upgrades that work well together

        public string GetDescription()
        {
            float currentValue = currentLevel > 0 ? levelValues[currentLevel - 1] : value;
            float nextValue = currentLevel < maxLevel ? levelValues[currentLevel] : 0;

            if (currentLevel >= maxLevel)
            {
                return $"{description} (MAX)";
            }

            return $"{description}\nLevel {currentLevel}/{maxLevel}\n" +
                   $"Current: {FormatValue(currentValue)} → Next: {FormatValue(nextValue)}";
        }

        private string FormatValue(float val)
        {
            switch (type)
            {
                case UpgradeType.AttackSpeed:
                case UpgradeType.MoveSpeed:
                case UpgradeType.ExperienceGain:
                case UpgradeType.CoinGain:
                    return $"+{val * 100f:0}%";
                case UpgradeType.CriticalChance:
                case UpgradeType.DodgeChance:
                    return $"{val * 100f:0}%";
                case UpgradeType.ProjectileCount:
                    return $"+{val:0}";
                default:
                    return $"+{val:0.0}";
            }
        }
    }

    public class UpgradeSystem : MonoBehaviour
    {
        [Header("Upgrades Database")]
        [SerializeField] private List<UpgradeData> allUpgrades;
        [SerializeField] private int upgradeChoices = 3;

        [Header("UI")]
        [SerializeField] private GameObject upgradePanel;
        [SerializeField] private GameObject upgradeButtonPrefab;
        [SerializeField] private Transform upgradeButtonContainer;
        [SerializeField] private float upgradePanelAnimationTime = 0.5f;

        [Header("Level System")]
        [SerializeField] private int currentLevel = 1;
        [SerializeField] private float currentExp = 0f;
        [SerializeField] private float expToNextLevel = 10f;
        [SerializeField] private float expScaling = 1.5f;
        [SerializeField] private Slider expBar;
        [SerializeField] private TextMeshProUGUI levelText;

        [Header("Upgrade Timing")]
        [SerializeField] private float upgradeInterval = 30f;
        private float nextUpgradeTime;
        private bool isChoosingUpgrade = false;

        [Header("Synergy System")]
        private Dictionary<UpgradeType, int> currentUpgrades = new Dictionary<UpgradeType, int>();
        private List<UpgradeData> activeUpgrades = new List<UpgradeData>();

        [Header("Effects")]
        [SerializeField] private GameObject levelUpEffectPrefab;
        [SerializeField] private AudioClip levelUpSound;

        private PlayerController player;
        private List<GameObject> currentUpgradeButtons = new List<GameObject>();

        void Start()
        {
            player = FindObjectOfType<PlayerController>();
            nextUpgradeTime = Time.time + upgradeInterval;

            // Initialize upgrades database if empty
            if (allUpgrades == null || allUpgrades.Count == 0)
            {
                InitializeDefaultUpgrades();
            }

            // Hide upgrade panel initially
            if (upgradePanel != null)
            {
                upgradePanel.SetActive(false);
            }

            UpdateUI();
        }

        void Update()
        {
            // Time-based upgrades
            if (Time.time >= nextUpgradeTime && !isChoosingUpgrade)
            {
                ShowUpgradeChoices();
                nextUpgradeTime = Time.time + upgradeInterval;
            }

            // Debug - force upgrade with key
            if (Input.GetKeyDown(KeyCode.U))
            {
                AddExperience(expToNextLevel);
            }
        }

        void InitializeDefaultUpgrades()
        {
            allUpgrades = new List<UpgradeData>
            {
                // Offensive Upgrades
                new UpgradeData {
                    name = "Damage Boost",
                    description = "Increase all damage dealt",
                    type = UpgradeType.Damage,
                    rarity = UpgradeRarity.Common,
                    value = 0.2f,
                    maxLevel = 10,
                    levelValues = new float[] {0.2f, 0.4f, 0.6f, 0.8f, 1.0f, 1.3f, 1.6f, 2.0f, 2.5f, 3.0f},
                    synergyWith = new UpgradeType[] {UpgradeType.CriticalChance}
                },
                new UpgradeData {
                    name = "Rapid Fire",
                    description = "Increase attack speed",
                    type = UpgradeType.AttackSpeed,
                    rarity = UpgradeRarity.Common,
                    value = 0.15f,
                    maxLevel = 8,
                    levelValues = new float[] {0.15f, 0.30f, 0.45f, 0.60f, 0.80f, 1.0f, 1.25f, 1.5f},
                    synergyWith = new UpgradeType[] {UpgradeType.ProjectileCount}
                },
                new UpgradeData {
                    name = "Multi Shot",
                    description = "Fire additional projectiles",
                    type = UpgradeType.ProjectileCount,
                    rarity = UpgradeRarity.Rare,
                    value = 1f,
                    maxLevel = 5,
                    levelValues = new float[] {1f, 2f, 3f, 4f, 5f},
                    synergyWith = new UpgradeType[] {UpgradeType.AttackSpeed}
                },
                new UpgradeData {
                    name = "Critical Strike",
                    description = "Chance to deal double damage",
                    type = UpgradeType.CriticalChance,
                    rarity = UpgradeRarity.Rare,
                    value = 0.1f,
                    maxLevel = 5,
                    levelValues = new float[] {0.1f, 0.2f, 0.3f, 0.4f, 0.5f},
                    synergyWith = new UpgradeType[] {UpgradeType.Damage}
                },
                new UpgradeData {
                    name = "Chain Lightning",
                    description = "Attacks chain to nearby enemies",
                    type = UpgradeType.ChainLightning,
                    rarity = UpgradeRarity.Epic,
                    value = 2f,
                    maxLevel = 3,
                    levelValues = new float[] {2f, 3f, 5f},
                    synergyWith = new UpgradeType[] {UpgradeType.Damage}
                },

                // Defensive Upgrades
                new UpgradeData {
                    name = "Health Boost",
                    description = "Increase maximum health",
                    type = UpgradeType.Health,
                    rarity = UpgradeRarity.Common,
                    value = 0.25f,
                    maxLevel = 10,
                    levelValues = new float[] {0.25f, 0.5f, 0.75f, 1.0f, 1.3f, 1.6f, 2.0f, 2.5f, 3.0f, 4.0f},
                    synergyWith = new UpgradeType[] {UpgradeType.HealthRegen}
                },
                new UpgradeData {
                    name = "Regeneration",
                    description = "Regenerate health over time",
                    type = UpgradeType.HealthRegen,
                    rarity = UpgradeRarity.Common,
                    value = 2f,
                    maxLevel = 5,
                    levelValues = new float[] {2f, 4f, 6f, 8f, 10f},
                    synergyWith = new UpgradeType[] {UpgradeType.Health}
                },
                new UpgradeData {
                    name = "Lifesteal",
                    description = "Heal for a percentage of damage dealt",
                    type = UpgradeType.Lifesteal,
                    rarity = UpgradeRarity.Rare,
                    value = 0.1f,
                    maxLevel = 5,
                    levelValues = new float[] {0.1f, 0.15f, 0.2f, 0.25f, 0.3f},
                    synergyWith = new UpgradeType[] {UpgradeType.Damage}
                },

                // Utility Upgrades
                new UpgradeData {
                    name = "Speed Boost",
                    description = "Increase movement speed",
                    type = UpgradeType.MoveSpeed,
                    rarity = UpgradeRarity.Common,
                    value = 0.15f,
                    maxLevel = 8,
                    levelValues = new float[] {0.15f, 0.3f, 0.45f, 0.6f, 0.75f, 0.9f, 1.05f, 1.2f},
                    synergyWith = new UpgradeType[] {UpgradeType.DodgeChance}
                },
                new UpgradeData {
                    name = "Lucky Charm",
                    description = "Increase experience gain",
                    type = UpgradeType.ExperienceGain,
                    rarity = UpgradeRarity.Common,
                    value = 0.2f,
                    maxLevel = 5,
                    levelValues = new float[] {0.2f, 0.4f, 0.6f, 0.8f, 1.0f},
                    synergyWith = new UpgradeType[] {UpgradeType.CoinGain}
                },

                // Special Ability Upgrades
                new UpgradeData {
                    name = "Enhanced Dash",
                    description = "Reduce dash cooldown and increase distance",
                    type = UpgradeType.DashUpgrade,
                    rarity = UpgradeRarity.Rare,
                    value = 0.25f,
                    maxLevel = 3,
                    levelValues = new float[] {0.25f, 0.5f, 0.75f},
                    synergyWith = new UpgradeType[] {UpgradeType.MoveSpeed}
                },
                new UpgradeData {
                    name = "Mega Bomb",
                    description = "Increase bomb radius and damage",
                    type = UpgradeType.BombUpgrade,
                    rarity = UpgradeRarity.Rare,
                    value = 0.5f,
                    maxLevel = 3,
                    levelValues = new float[] {0.5f, 1.0f, 1.5f},
                    synergyWith = new UpgradeType[] {UpgradeType.Damage}
                }
            };
        }

        public void AddExperience(float amount)
        {
            currentExp += amount;

            while (currentExp >= expToNextLevel)
            {
                LevelUp();
            }

            UpdateUI();
        }

        void LevelUp()
        {
            currentLevel++;
            currentExp -= expToNextLevel;
            expToNextLevel *= expScaling;

            // Show effects
            if (levelUpEffectPrefab != null && player != null)
            {
                Instantiate(levelUpEffectPrefab, player.transform.position, Quaternion.identity);
            }

            // Play sound
            if (levelUpSound != null)
            {
                AudioSource.PlayClipAtPoint(levelUpSound, transform.position);
            }

            // Show upgrade choices
            ShowUpgradeChoices();
        }

        void ShowUpgradeChoices()
        {
            isChoosingUpgrade = true;
            Time.timeScale = 0f; // Pause game

            // Clear old buttons
            foreach (var button in currentUpgradeButtons)
            {
                Destroy(button);
            }
            currentUpgradeButtons.Clear();

            // Get random upgrades
            List<UpgradeData> choices = GetRandomUpgrades(upgradeChoices);

            // Create UI buttons
            if (upgradePanel != null)
            {
                upgradePanel.SetActive(true);

                foreach (var upgrade in choices)
                {
                    CreateUpgradeButton(upgrade);
                }
            }
        }

        List<UpgradeData> GetRandomUpgrades(int count)
        {
            List<UpgradeData> available = new List<UpgradeData>();
            List<UpgradeData> choices = new List<UpgradeData>();

            // Filter available upgrades
            foreach (var upgrade in allUpgrades)
            {
                if (upgrade.currentLevel < upgrade.maxLevel)
                {
                    available.Add(upgrade);
                }
            }

            // Prioritize synergies
            List<UpgradeData> synergyUpgrades = GetSynergyUpgrades(available);

            // Add synergy upgrades first
            foreach (var synergy in synergyUpgrades)
            {
                if (choices.Count < count && !choices.Contains(synergy))
                {
                    choices.Add(synergy);
                }
            }

            // Fill remaining with random
            while (choices.Count < count && available.Count > 0)
            {
                int randomIndex = Random.Range(0, available.Count);
                UpgradeData randomUpgrade = available[randomIndex];

                if (!choices.Contains(randomUpgrade))
                {
                    choices.Add(randomUpgrade);
                }
                available.RemoveAt(randomIndex);
            }

            return choices;
        }

        List<UpgradeData> GetSynergyUpgrades(List<UpgradeData> available)
        {
            List<UpgradeData> synergies = new List<UpgradeData>();

            foreach (var owned in activeUpgrades)
            {
                if (owned.synergyWith != null)
                {
                    foreach (var synergyType in owned.synergyWith)
                    {
                        var synergyUpgrade = available.Find(u => u.type == synergyType);
                        if (synergyUpgrade != null && !synergies.Contains(synergyUpgrade))
                        {
                            synergies.Add(synergyUpgrade);
                        }
                    }
                }
            }

            return synergies;
        }

        void CreateUpgradeButton(UpgradeData upgrade)
        {
            GameObject button = Instantiate(upgradeButtonPrefab, upgradeButtonContainer);
            currentUpgradeButtons.Add(button);

            // Setup button UI
            Button btn = button.GetComponent<Button>();
            btn.onClick.AddListener(() => SelectUpgrade(upgrade));

            // Set icon
            Image iconImage = button.transform.Find("Icon")?.GetComponent<Image>();
            if (iconImage != null && upgrade.icon != null)
            {
                iconImage.sprite = upgrade.icon;
            }

            // Set name
            TextMeshProUGUI nameText = button.transform.Find("Name")?.GetComponent<TextMeshProUGUI>();
            if (nameText != null)
            {
                nameText.text = upgrade.name;
            }

            // Set description
            TextMeshProUGUI descText = button.transform.Find("Description")?.GetComponent<TextMeshProUGUI>();
            if (descText != null)
            {
                descText.text = upgrade.GetDescription();
            }

            // Set rarity color
            SetRarityColor(button, upgrade.rarity);
        }

        void SetRarityColor(GameObject button, UpgradeRarity rarity)
        {
            Color color = Color.white;
            switch (rarity)
            {
                case UpgradeRarity.Common:
                    color = Color.white;
                    break;
                case UpgradeRarity.Rare:
                    color = new Color(0.3f, 0.6f, 1f);
                    break;
                case UpgradeRarity.Epic:
                    color = new Color(0.7f, 0.3f, 1f);
                    break;
                case UpgradeRarity.Legendary:
                    color = new Color(1f, 0.6f, 0f);
                    break;
            }

            Image border = button.transform.Find("Border")?.GetComponent<Image>();
            if (border != null)
            {
                border.color = color;
            }
        }

        void SelectUpgrade(UpgradeData upgrade)
        {
            // Apply upgrade
            upgrade.currentLevel++;
            if (!activeUpgrades.Contains(upgrade))
            {
                activeUpgrades.Add(upgrade);
            }

            // Apply to player
            if (player != null)
            {
                player.ApplyUpgrade(upgrade);
            }

            // Track upgrade
            if (!currentUpgrades.ContainsKey(upgrade.type))
            {
                currentUpgrades[upgrade.type] = 0;
            }
            currentUpgrades[upgrade.type]++;

            // Hide panel and resume
            if (upgradePanel != null)
            {
                upgradePanel.SetActive(false);
            }

            isChoosingUpgrade = false;
            Time.timeScale = 1f;
        }

        void UpdateUI()
        {
            if (expBar != null)
            {
                expBar.value = currentExp / expToNextLevel;
            }

            if (levelText != null)
            {
                levelText.text = $"Level {currentLevel}";
            }
        }

        public List<UpgradeData> GetActiveUpgrades() => activeUpgrades;
        public int GetCurrentLevel() => currentLevel;
    }
}