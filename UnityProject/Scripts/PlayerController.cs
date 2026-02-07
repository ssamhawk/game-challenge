using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace CosmicSurvivors
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private Joystick movementJoystick;
        private Vector2 moveDirection;
        private Rigidbody2D rb;

        [Header("Combat")]
        [SerializeField] private float maxHealth = 100f;
        private float currentHealth;
        [SerializeField] private float invincibilityDuration = 1f;
        private bool isInvincible = false;

        [Header("Auto-Shooting")]
        [SerializeField] private GameObject bulletPrefab;
        [SerializeField] private Transform firePoint;
        [SerializeField] private float fireRate = 0.5f;
        [SerializeField] private float bulletDamage = 10f;
        [SerializeField] private int projectileCount = 1;
        [SerializeField] private float spreadAngle = 0f;
        private float nextFireTime;

        [Header("Abilities")]
        [SerializeField] private float dashSpeed = 20f;
        [SerializeField] private float dashDuration = 0.2f;
        [SerializeField] private float dashCooldown = 3f;
        private float dashCooldownTimer;
        private bool isDashing;

        [SerializeField] private float bombRadius = 5f;
        [SerializeField] private float bombDamage = 50f;
        [SerializeField] private float bombCooldown = 10f;
        private float bombCooldownTimer;
        [SerializeField] private GameObject bombEffectPrefab;

        [Header("Special Ability")]
        public enum SpecialType { Laser, Freeze, Shield }
        public SpecialType currentSpecial = SpecialType.Laser;
        [SerializeField] private float specialCooldown = 15f;
        private float specialCooldownTimer;

        [Header("Stats")]
        public float damageMultiplier = 1f;
        public float attackSpeedMultiplier = 1f;
        public float moveSpeedMultiplier = 1f;
        public float healthMultiplier = 1f;
        public int additionalProjectiles = 0;

        [Header("Events")]
        public UnityEvent<float> OnHealthChanged;
        public UnityEvent OnPlayerDeath;
        public UnityEvent<int> OnEnemyKilled;

        [Header("Effects")]
        [SerializeField] private GameObject hitEffectPrefab;
        [SerializeField] private GameObject levelUpEffectPrefab;

        private Camera mainCamera;
        private int enemiesKilled = 0;
        private float survivalTime = 0f;

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            mainCamera = Camera.main;

            currentHealth = maxHealth * healthMultiplier;
            OnHealthChanged?.Invoke(currentHealth / (maxHealth * healthMultiplier));

            // Start auto-shooting
            StartCoroutine(AutoShoot());
        }

        void Update()
        {
            if (isDashing) return;

            // Movement input (joystick or keyboard for testing)
            if (movementJoystick != null)
            {
                moveDirection = new Vector2(movementJoystick.Horizontal, movementJoystick.Vertical);
            }
            else
            {
                // Keyboard fallback for testing
                moveDirection = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            }

            // Update cooldown timers
            if (dashCooldownTimer > 0) dashCooldownTimer -= Time.deltaTime;
            if (bombCooldownTimer > 0) bombCooldownTimer -= Time.deltaTime;
            if (specialCooldownTimer > 0) specialCooldownTimer -= Time.deltaTime;

            // Update survival time
            survivalTime += Time.deltaTime;

            // Ability inputs (for testing - will be UI buttons)
            if (Input.GetKeyDown(KeyCode.Space)) UseDash();
            if (Input.GetKeyDown(KeyCode.Q)) UseBomb();
            if (Input.GetKeyDown(KeyCode.E)) UseSpecial();
        }

        void FixedUpdate()
        {
            if (!isDashing)
            {
                Move();
            }
        }

        void Move()
        {
            rb.velocity = moveDirection.normalized * moveSpeed * moveSpeedMultiplier;

            // Rotate player to face movement direction
            if (moveDirection != Vector2.zero)
            {
                float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg - 90f;
                transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
            }
        }

        IEnumerator AutoShoot()
        {
            while (true)
            {
                yield return new WaitForSeconds(fireRate / attackSpeedMultiplier);

                // Find nearest enemy
                GameObject nearestEnemy = FindNearestEnemy();
                if (nearestEnemy != null)
                {
                    // Shoot at nearest enemy
                    Vector2 direction = (nearestEnemy.transform.position - transform.position).normalized;
                    Shoot(direction);
                }
            }
        }

        void Shoot(Vector2 direction)
        {
            int totalProjectiles = projectileCount + additionalProjectiles;
            float angleStep = spreadAngle / (totalProjectiles - 1);
            float startAngle = -spreadAngle / 2;

            for (int i = 0; i < totalProjectiles; i++)
            {
                float currentAngle = startAngle + (angleStep * i);
                Vector2 shootDirection = Quaternion.Euler(0, 0, currentAngle) * direction;

                GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
                Bullet bulletScript = bullet.GetComponent<Bullet>();
                if (bulletScript != null)
                {
                    bulletScript.Initialize(shootDirection, bulletDamage * damageMultiplier);
                }
            }
        }

        GameObject FindNearestEnemy()
        {
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
            GameObject nearest = null;
            float minDistance = float.MaxValue;

            foreach (GameObject enemy in enemies)
            {
                float distance = Vector2.Distance(transform.position, enemy.transform.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearest = enemy;
                }
            }

            return nearest;
        }

        public void UseDash()
        {
            if (dashCooldownTimer > 0 || isDashing) return;

            StartCoroutine(DashCoroutine());
            dashCooldownTimer = dashCooldown;
        }

        IEnumerator DashCoroutine()
        {
            isDashing = true;
            isInvincible = true;

            float originalSpeed = moveSpeed;
            moveSpeed = dashSpeed;

            // Create dash effect
            // TODO: Add dash trail effect

            yield return new WaitForSeconds(dashDuration);

            moveSpeed = originalSpeed;
            isDashing = false;

            yield return new WaitForSeconds(0.3f);
            isInvincible = false;
        }

        public void UseBomb()
        {
            if (bombCooldownTimer > 0) return;

            // Damage all enemies in radius
            Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, bombRadius);
            foreach (Collider2D enemy in enemies)
            {
                if (enemy.CompareTag("Enemy"))
                {
                    enemy.GetComponent<Enemy>()?.TakeDamage(bombDamage * damageMultiplier);
                }
            }

            // Create bomb effect
            if (bombEffectPrefab != null)
            {
                Instantiate(bombEffectPrefab, transform.position, Quaternion.identity);
            }

            bombCooldownTimer = bombCooldown;
        }

        public void UseSpecial()
        {
            if (specialCooldownTimer > 0) return;

            switch (currentSpecial)
            {
                case SpecialType.Laser:
                    StartCoroutine(LaserBeam());
                    break;
                case SpecialType.Freeze:
                    FreezeAllEnemies();
                    break;
                case SpecialType.Shield:
                    StartCoroutine(ActivateShield());
                    break;
            }

            specialCooldownTimer = specialCooldown;
        }

        IEnumerator LaserBeam()
        {
            // TODO: Implement laser beam visual
            // For now, just damage enemies in a line
            RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, transform.up, 20f);
            foreach (RaycastHit2D hit in hits)
            {
                if (hit.collider.CompareTag("Enemy"))
                {
                    hit.collider.GetComponent<Enemy>()?.TakeDamage(100f * damageMultiplier);
                }
            }
            yield return null;
        }

        void FreezeAllEnemies()
        {
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
            foreach (GameObject enemy in enemies)
            {
                enemy.GetComponent<Enemy>()?.Freeze(3f);
            }
        }

        IEnumerator ActivateShield()
        {
            isInvincible = true;
            // TODO: Add shield visual effect
            yield return new WaitForSeconds(5f);
            isInvincible = false;
        }

        public void TakeDamage(float damage)
        {
            if (isInvincible) return;

            currentHealth -= damage;
            OnHealthChanged?.Invoke(currentHealth / (maxHealth * healthMultiplier));

            if (currentHealth <= 0)
            {
                Die();
            }
            else
            {
                StartCoroutine(InvincibilityFrames());
            }

            // Hit effect
            if (hitEffectPrefab != null)
            {
                Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
            }
        }

        IEnumerator InvincibilityFrames()
        {
            isInvincible = true;

            // Flash effect
            SpriteRenderer sprite = GetComponent<SpriteRenderer>();
            for (int i = 0; i < 5; i++)
            {
                sprite.enabled = false;
                yield return new WaitForSeconds(invincibilityDuration / 10);
                sprite.enabled = true;
                yield return new WaitForSeconds(invincibilityDuration / 10);
            }

            isInvincible = false;
        }

        public void Heal(float amount)
        {
            currentHealth = Mathf.Min(currentHealth + amount, maxHealth * healthMultiplier);
            OnHealthChanged?.Invoke(currentHealth / (maxHealth * healthMultiplier));
        }

        void Die()
        {
            OnPlayerDeath?.Invoke();

            // Save stats
            GameManager.Instance.OnGameOver(enemiesKilled, survivalTime);

            gameObject.SetActive(false);
        }

        public void OnEnemyKilledByPlayer()
        {
            enemiesKilled++;
            OnEnemyKilled?.Invoke(enemiesKilled);
        }

        public void ApplyUpgrade(UpgradeData upgrade)
        {
            switch (upgrade.type)
            {
                case UpgradeType.Damage:
                    damageMultiplier += upgrade.value;
                    break;
                case UpgradeType.AttackSpeed:
                    attackSpeedMultiplier += upgrade.value;
                    break;
                case UpgradeType.MoveSpeed:
                    moveSpeedMultiplier += upgrade.value;
                    break;
                case UpgradeType.Health:
                    healthMultiplier += upgrade.value;
                    Heal(maxHealth * upgrade.value);
                    break;
                case UpgradeType.ProjectileCount:
                    additionalProjectiles += (int)upgrade.value;
                    break;
            }

            // Level up effect
            if (levelUpEffectPrefab != null)
            {
                Instantiate(levelUpEffectPrefab, transform.position, Quaternion.identity);
            }
        }

        // Getters for UI
        public float GetDashCooldownPercent() => 1f - (dashCooldownTimer / dashCooldown);
        public float GetBombCooldownPercent() => 1f - (bombCooldownTimer / bombCooldown);
        public float GetSpecialCooldownPercent() => 1f - (specialCooldownTimer / specialCooldown);
    }
}