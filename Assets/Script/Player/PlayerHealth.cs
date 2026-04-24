using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;
    public GameOverManager gameOverManager;

    public HealthBar healthBar;

    void Start()
    {
        currentHealth = maxHealth;

        if (healthBar != null)
        {
            healthBar.UpdateHealth(currentHealth, maxHealth);
        }
    }

    public void TakeDamage(float damage)
    {
        if (currentHealth <= 0) return;

        currentHealth -= damage;
        if (healthBar != null) healthBar.UpdateHealth(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            if (CameraShake.Instance != null) CameraShake.Instance.Shake(0.2f, 0.5f);
            StartCoroutine(HitStopRoutine());
        }
    }

    IEnumerator HitStopRoutine()
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(0.05f);

        if (currentHealth > 0)
        {
            Time.timeScale = 1f;
        }
    }

    void Die()
    {
        Debug.Log("💀 GAME OVER! 💀");
        Time.timeScale = 0f;

        gameOverManager.ShowGameOver();
    }
}