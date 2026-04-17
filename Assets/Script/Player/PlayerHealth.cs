using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;
    public GameOverManager gameOverManager;

    public HealthBar healthBar; // 🌟 1. เพิ่มตัวแปรเพื่ออ้างอิงถึงหลอดเลือด

    void Start()
    {
        currentHealth = maxHealth;

        // 🌟 2. อัปเดตหลอดเลือดให้เต็มตั้งแต่เริ่มเกม
        if (healthBar != null)
        {
            healthBar.UpdateHealth(currentHealth, maxHealth);
        }
    }

    public void TakeDamage(float damage)
    {
        if (currentHealth <= 0) return; // ถ้าตายแล้ว ไม่ต้องคำนวณซ้ำ

        currentHealth -= damage;
        if (healthBar != null) healthBar.UpdateHealth(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            // 🌟 สั่นจอและกระตุกเวลา "เฉพาะตอนที่ยังไม่ตาย" เท่านั้น
            if (CameraShake.Instance != null) CameraShake.Instance.Shake(0.2f, 0.5f);
            StartCoroutine(HitStopRoutine());
        }
    }

    IEnumerator HitStopRoutine()
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(0.05f);

        // 🌟 จุดสำคัญ: ก่อนจะเดินเวลาต่อ ต้องเช็กว่าผู้เล่นยังไม่ตาย
        if (currentHealth > 0)
        {
            Time.timeScale = 1f;
        }
    }

    void Die()
    {
        Debug.Log("💀 GAME OVER! 💀");
        Time.timeScale = 0f; // หยุดเวลาถาวร

        gameOverManager.ShowGameOver();
    }
}