using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    [Header("Enemy Stats")]
    public float maxHealth = 100f;
    private float currentHealth;

    [Header("VFX & Feedback")]
    public GameObject deathParticlePrefab; // Assign shattered glass particle prefab
    public int scoreValue = 100;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        // 1. Instantiate visual particle burst
        if (deathParticlePrefab != null)
        {
            Instantiate(deathParticlePrefab, transform.position, transform.rotation);
        }

        // 2. Trigger Game Manager events (Score & Shake)
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(scoreValue);
            GameManager.Instance.TriggerCameraShake(0.15f, 0.2f);
        }

        // 3. Destroy enemy
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Projectile"))
        {
            TakeDamage(50f);
            Destroy(other.gameObject); // Clean up projectile (or return to pool)
        }
    }
}
