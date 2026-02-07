using System.Collections;
using UnityEngine;

namespace CosmicSurvivors
{
    public class Enemy : MonoBehaviour
    {
        [Header("Stats")]
        [SerializeField] private float maxHealth = 20f;
        [SerializeField] private float moveSpeed = 3f;
        [SerializeField] private float damage = 10f;
        [SerializeField] private float attackRange = 1.5f;
        [SerializeField] private float attackCooldown = 1f;
        [SerializeField] private int expValue = 1;
        [SerializeField] private int coinValue = 1;

        private float currentHealth;
        private float nextAttackTime;
        private bool isFrozen = false;
        private bool isDead = false;

        [Header("Movement")]
        [SerializeField] private MovementType movementType = MovementType.Direct;
        public enum MovementType { Direct, Zigzag, Circle, Teleport }

        [Header("Special Abilities")]
        [SerializeField] private bool canShoot = false;
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private float shootRange = 5f;
        [SerializeField] private float shootCooldown = 2f;
        private float nextShootTime;

        [Header("Drops")]
        [SerializeField] private GameObject experienceOrbPrefab;
        [SerializeField] private GameObject coinPrefab;
        [SerializeField] private GameObject healthOrbPrefab;
        [SerializeField] [Range(0, 100)] private float healthDropChance = 5f;
        [SerializeField] [Range(0, 100)] private float specialDropChance = 2f;

        [Header("Effects")]
        [SerializeField] private GameObject deathEffectPrefab;
        [SerializeField] private GameObject hitEffectPrefab;

        private Transform player;
        private Rigidbody2D rb;
        private SpriteRenderer spriteRenderer;
        private Vector2 movementDirection;
        private float zigzagTimer = 0f;
        private float circleAngle = 0f;

        void Start()
        {
            currentHealth = maxHealth;
            rb = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();

            player = GameObject.FindGameObjectWithTag("Player")?.transform;

            // Scale health based on game time (difficulty scaling)
            float difficultyMultiplier = 1f + (GameManager.Instance?.GetDifficultyMultiplier() ?? 0f);
            maxHealth *= difficultyMultiplier;
            currentHealth = maxHealth;
            damage *= difficultyMultiplier;
        }

        void Update()
        {
            if (isDead || isFrozen || player == null) return;

            // Movement
            switch (movementType)
            {
                case MovementType.Direct:
                    MoveDirectly();
                    break;
                case MovementType.Zigzag:
                    MoveZigzag();
                    break;
                case MovementType.Circle:
                    MoveInCircle();
                    break;
                case MovementType.Teleport:
                    MoveTeleport();
                    break;
            }

            // Check if in attack range
            float distanceToPlayer = Vector2.Distance(transform.position, player.position);

            if (distanceToPlayer <= attackRange && Time.time >= nextAttackTime)
            {
                AttackPlayer();
                nextAttackTime = Time.time + attackCooldown;
            }

            // Shooting enemies
            if (canShoot && distanceToPlayer <= shootRange && Time.time >= nextShootTime)
            {
                ShootAtPlayer();
                nextShootTime = Time.time + shootCooldown;
            }

            // Rotate to face player
            Vector2 direction = (player.position - transform.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }

        void FixedUpdate()
        {
            if (!isDead && !isFrozen && player != null)
            {
                rb.velocity = movementDirection * moveSpeed;
            }
        }

        void MoveDirectly()
        {
            movementDirection = (player.position - transform.position).normalized;
        }

        void MoveZigzag()
        {
            zigzagTimer += Time.deltaTime;
            Vector2 toPlayer = (player.position - transform.position).normalized;
            float zigzagOffset = Mathf.Sin(zigzagTimer * 5f) * 2f;
            Vector2 perpendicular = new Vector2(-toPlayer.y, toPlayer.x);
            movementDirection = toPlayer + perpendicular * zigzagOffset * 0.3f;
        }

        void MoveInCircle()
        {
            circleAngle += Time.deltaTime * 2f;
            float radius = 5f;
            Vector2 circlePos = new Vector2(
                Mathf.Cos(circleAngle) * radius,
                Mathf.Sin(circleAngle) * radius
            );
            Vector2 targetPos = (Vector2)player.position + circlePos;
            movementDirection = (targetPos - (Vector2)transform.position).normalized;
        }

        void MoveTeleport()
        {
            // Move normally most of the time
            MoveDirectly();

            // Occasionally teleport
            if (Random.Range(0f, 1f) < 0.01f) // 1% chance per frame
            {
                TeleportNearPlayer();
            }
        }

        void TeleportNearPlayer()
        {
            Vector2 randomOffset = Random.insideUnitCircle.normalized * Random.Range(3f, 6f);
            transform.position = player.position + (Vector3)randomOffset;

            // Teleport effect
            // TODO: Add teleport visual effect
        }

        void AttackPlayer()
        {
            PlayerController playerController = player.GetComponent<PlayerController>();
            playerController?.TakeDamage(damage);
        }

        void ShootAtPlayer()
        {
            if (projectilePrefab != null)
            {
                GameObject projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
                EnemyProjectile projScript = projectile.GetComponent<EnemyProjectile>();
                if (projScript != null)
                {
                    Vector2 direction = (player.position - transform.position).normalized;
                    projScript.Initialize(direction, damage);
                }
            }
        }

        public void TakeDamage(float damageAmount)
        {
            if (isDead) return;

            currentHealth -= damageAmount;

            // Flash effect
            StartCoroutine(DamageFlash());

            // Hit effect
            if (hitEffectPrefab != null)
            {
                Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
            }

            // Damage numbers
            DamageNumberManager.Instance?.ShowDamageNumber(transform.position, damageAmount);

            if (currentHealth <= 0)
            {
                Die();
            }
        }

        IEnumerator DamageFlash()
        {
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            if (!isDead)
            {
                spriteRenderer.color = Color.white;
            }
        }

        void Die()
        {
            if (isDead) return;
            isDead = true;

            // Drop items
            DropLoot();

            // Death effect
            if (deathEffectPrefab != null)
            {
                Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
            }

            // Notify game manager
            GameManager.Instance?.OnEnemyKilled(this);

            // Notify player
            player?.GetComponent<PlayerController>()?.OnEnemyKilledByPlayer();

            Destroy(gameObject);
        }

        void DropLoot()
        {
            // Always drop experience
            if (experienceOrbPrefab != null)
            {
                for (int i = 0; i < expValue; i++)
                {
                    Vector2 randomOffset = Random.insideUnitCircle * 0.5f;
                    Instantiate(experienceOrbPrefab, transform.position + (Vector3)randomOffset, Quaternion.identity);
                }
            }

            // Always drop coins
            if (coinPrefab != null)
            {
                for (int i = 0; i < coinValue; i++)
                {
                    Vector2 randomOffset = Random.insideUnitCircle * 0.5f;
                    Instantiate(coinPrefab, transform.position + (Vector3)randomOffset, Quaternion.identity);
                }
            }

            // Chance to drop health
            if (Random.Range(0f, 100f) < healthDropChance && healthOrbPrefab != null)
            {
                Instantiate(healthOrbPrefab, transform.position, Quaternion.identity);
            }

            // Chance for special drop
            if (Random.Range(0f, 100f) < specialDropChance)
            {
                // TODO: Drop special items (crystals, power-ups)
            }
        }

        public void Freeze(float duration)
        {
            StartCoroutine(FreezeCoroutine(duration));
        }

        IEnumerator FreezeCoroutine(float duration)
        {
            isFrozen = true;
            spriteRenderer.color = new Color(0.5f, 0.5f, 1f); // Blue tint
            rb.velocity = Vector2.zero;

            yield return new WaitForSeconds(duration);

            isFrozen = false;
            spriteRenderer.color = Color.white;
        }

        public void SetDifficulty(float multiplier)
        {
            maxHealth *= multiplier;
            currentHealth = maxHealth;
            damage *= multiplier;
            moveSpeed *= Mathf.Min(1.5f, multiplier); // Cap speed increase
        }

        // For boss enemies
        public void SetAsBoss(float healthMultiplier = 10f, float sizeMultiplier = 2f)
        {
            maxHealth *= healthMultiplier;
            currentHealth = maxHealth;
            damage *= 2f;
            expValue *= 10;
            coinValue *= 10;

            transform.localScale *= sizeMultiplier;

            // Boss always has special abilities
            canShoot = true;
            healthDropChance = 50f;
            specialDropChance = 25f;
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                AttackPlayer();
            }
        }

        // Getters
        public float GetHealthPercentage() => currentHealth / maxHealth;
        public bool IsBoss() => maxHealth > 100f; // Simple check
        public int GetExpValue() => expValue;
        public int GetCoinValue() => coinValue;
    }
}