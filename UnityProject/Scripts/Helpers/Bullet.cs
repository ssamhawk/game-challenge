using UnityEngine;

namespace CosmicSurvivors
{
    public class Bullet : MonoBehaviour
    {
        [Header("Bullet Settings")]
        [SerializeField] private float speed = 10f;
        [SerializeField] private float lifetime = 3f;
        [SerializeField] private float damage = 10f;
        [SerializeField] private bool piercing = false;
        [SerializeField] private int pierceCount = 1;

        private Vector2 direction;
        private Rigidbody2D rb;
        private int currentPierces = 0;

        [Header("Effects")]
        [SerializeField] private GameObject hitEffectPrefab;
        [SerializeField] private bool explosive = false;
        [SerializeField] private float explosionRadius = 2f;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        public void Initialize(Vector2 dir, float dmg)
        {
            direction = dir.normalized;
            damage = dmg;

            // Set velocity
            rb.velocity = direction * speed;

            // Rotate bullet to face direction
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle - 90f, Vector3.forward);

            // Destroy after lifetime
            Destroy(gameObject, lifetime);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Enemy"))
            {
                Enemy enemy = other.GetComponent<Enemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);

                    // Explosive damage
                    if (explosive)
                    {
                        Explode();
                    }

                    // Hit effect
                    if (hitEffectPrefab != null)
                    {
                        Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
                    }

                    // Handle piercing
                    currentPierces++;
                    if (!piercing || currentPierces >= pierceCount)
                    {
                        Destroy(gameObject);
                    }
                }
            }
            else if (other.CompareTag("Wall"))
            {
                Destroy(gameObject);
            }
        }

        void Explode()
        {
            Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
            foreach (var col in enemies)
            {
                if (col.CompareTag("Enemy"))
                {
                    col.GetComponent<Enemy>()?.TakeDamage(damage * 0.5f);
                }
            }
        }

        public void SetPiercing(bool value, int count = 3)
        {
            piercing = value;
            pierceCount = count;
        }

        public void SetExplosive(bool value, float radius = 2f)
        {
            explosive = value;
            explosionRadius = radius;
        }
    }
}