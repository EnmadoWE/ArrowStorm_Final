using UnityEngine;
using System.Collections;

public class EnemyShooter : MonoBehaviour
{
    [Header("Stats")]
    public float baseMoveSpeed = 2f;
    public float maxHealth = 20f;
    public float stopDistance = 6f;

    // 🌟 เพิ่มตัวแปรสำหรับ Visual Effect
    [Header("Status Visuals")]
    public GameObject fireEffect;
    public GameObject iceEffect;
    public GameObject damagePopupPrefab;

    [Header("Combat")]
    public GameObject enemyBulletPrefab;
    public Transform firePoint;
    public float fireRate = 2f;

    [Header("Audio")]
    public AudioClip hitSound;   // เสียงตอนโดนตี
    public AudioClip deathSound; // เสียงตอนตาย
    private AudioSource audioSource;

    private float currentMoveSpeed;
    private float fireTimer;
    private float currentHealth;
    private Transform playerTarget;
    private Rigidbody2D rb;

    private bool isDead = false; // 🌟 เพิ่มบรรทัดนี้เพื่อป้องกันการตายซ้ำ
    private bool isOnFire = false;
    private SpriteRenderer sr;

    void Start()
    {
        currentHealth = maxHealth;
        currentMoveSpeed = baseMoveSpeed; // เริ่มต้นใช้ความเร็วปกติ
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        if (fireEffect != null) fireEffect.SetActive(false);
        if (iceEffect != null) iceEffect.SetActive(false);

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerTarget = player.transform;

        audioSource = GetComponent<AudioSource>();
    }

    void FixedUpdate()
    {
        if (playerTarget != null)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, playerTarget.position);

            if (distanceToPlayer > stopDistance)
            {
                Vector2 direction = (playerTarget.position - transform.position).normalized;
                rb.MovePosition(rb.position + direction * currentMoveSpeed * Time.fixedDeltaTime);
            }
            else
            {
                fireTimer -= Time.fixedDeltaTime;
                if (fireTimer <= 0)
                {
                    Shoot();
                    fireTimer = fireRate;
                }
            }
        }
    }

    void Shoot()
    {
        if (enemyBulletPrefab != null && firePoint != null)
        {
            Vector2 direction = (playerTarget.position - firePoint.position).normalized;
            GameObject bullet = Instantiate(enemyBulletPrefab, firePoint.position, Quaternion.identity);
            bullet.GetComponent<EnemyBullet>().Setup(direction);
        }
    }

    // 🌟 ระบบรับดาเมจ และเด้งตัวเลข
    public void TakeDamage(float damageAmount, bool isFireDamage = false)
    {
        if (isDead) return;

        // 🌟 เล่นเสียงตอนโดนทำดาเมจ
        if (hitSound != null && audioSource != null)
        {
            // ปรับ Pitch สุ่มนิดหน่อยให้เสียงร้องไม่ซ้ำซากเกินไป
            audioSource.pitch = Random.Range(0.8f, 1.2f);
            audioSource.PlayOneShot(hitSound);
        }

        currentHealth -= damageAmount;

        if (damagePopupPrefab != null)
        {
            Vector3 popupPosition = transform.position + new Vector3(0, 0.5f, 0);
            GameObject popupInfo = Instantiate(damagePopupPrefab, popupPosition, Quaternion.identity);
            Color damageColor = isFireDamage ? new Color(1f, 0.5f, 0f) : Color.white;
            popupInfo.GetComponent<DamagePopup>().Setup(damageAmount, damageColor);
        }

        if (currentHealth <= 0) Die();
    }

    // 🌟 ระบบไฟเผา
    public void ApplyFire()
    {
        if (!isOnFire) StartCoroutine(FireRoutine());
    }

    IEnumerator FireRoutine()
    {
        isOnFire = true;
        sr.color = Color.red;
        if (fireEffect != null) fireEffect.SetActive(true);

        for (int i = 0; i < 3; i++)
        {
            yield return new WaitForSeconds(1f);
            TakeDamage(10f, true);
        }

        sr.color = Color.white;
        if (fireEffect != null) fireEffect.SetActive(false);
        isOnFire = false;
    }

    // 🌟 ระบบแช่แข็ง
    public void ApplyIce()
    {
        StartCoroutine(IceRoutine());
    }

    IEnumerator IceRoutine()
    {
        sr.color = Color.cyan;
        currentMoveSpeed = baseMoveSpeed * 0.5f;
        if (iceEffect != null) iceEffect.SetActive(true);

        yield return new WaitForSeconds(2f);

        currentMoveSpeed = baseMoveSpeed;
        if (!isOnFire) sr.color = Color.white;
        if (iceEffect != null) iceEffect.SetActive(false);
    }

    void Die()
    {
        isDead = true;

        // 🌟 ใช้คำสั่ง PlayClipAtPoint ทริคนี้จะสร้างลำโพงล่องหนขึ้นมาเล่นเสียงตรงจุดที่มันตาย
        // ทำให้เสียงดังจนจบได้แม้ว่าตัวละครศัตรูจะถูกลบทิ้ง (Destroy) ไปแล้ว!
        if (deathSound != null)
        {
            AudioSource.PlayClipAtPoint(deathSound, transform.position, 1f); // 1f คือความดัง 100%
        }

        FindFirstObjectByType<WaveSpawner>().OnEnemyDied();
        Destroy(gameObject);
    }
}