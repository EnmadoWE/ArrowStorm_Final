using UnityEngine;
using System.Collections;

public class EnemyMelee : MonoBehaviour
{
    [Header("Offense")]
    public float damageToPlayer = 10f; // ดาเมจที่ทำกับผู้เล่น
    public float attackRate = 1f;      // โจมตีซ้ำทุกๆ 1 วินาทีถ้าเดินชนค้างไว้
    private float attackTimer = 0f;

    [Header("Stats")]
    public float baseMoveSpeed = 3f;
    public float maxHealth = 30f;

    // 🌟 ตัวแปรใหม่สำหรับลากไอคอน Effect มาใส่
    [Header("Status Visuals")]
    public GameObject fireEffect;
    public GameObject iceEffect;
    public GameObject damagePopupPrefab; // 🌟 เพิ่มบรรทัดนี้

    private float currentHealth;
    private float currentMoveSpeed;
    private Transform playerTarget;
    private Rigidbody2D rb;

    private bool isDead = false; // 🌟 เพิ่มบรรทัดนี้เพื่อป้องกันการตายซ้ำ
    private bool isOnFire = false;
    private SpriteRenderer sr;

    void Start()
    {
        currentHealth = maxHealth;
        currentMoveSpeed = baseMoveSpeed;
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        // ให้แน่ใจว่าปิด Effect ไว้ตอนเกิด
        if (fireEffect != null) fireEffect.SetActive(false);
        if (iceEffect != null) iceEffect.SetActive(false);

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerTarget = player.transform;
    }

    void FixedUpdate()
    {
        attackTimer -= Time.fixedDeltaTime; // 🌟 เติมนับเวลาคูลดาวน์โจมตี

        if (playerTarget != null)
        {
            Vector2 direction = (playerTarget.position - transform.position).normalized;
            rb.MovePosition(rb.position + direction * currentMoveSpeed * Time.fixedDeltaTime);
        }
    }

    // 🌟 เพิ่มตัวแปร isFireDamage เพื่อเช็กว่าดาเมจมาจากไฟหรือตีปกติ
    public void TakeDamage(float damageAmount, bool isFireDamage = false)
    {
        if (isDead) return; // 🌟 ถ้าตายแล้ว ให้หยุดการทำงานฟังก์ชันนี้ทันที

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

    public void ApplyFire()
    {
        if (!isOnFire) StartCoroutine(FireRoutine());
    }

    IEnumerator FireRoutine()
    {
        isOnFire = true;
        sr.color = Color.red;
        if (fireEffect != null) fireEffect.SetActive(true); // 🌟 เปิดไอคอนไฟ

        for (int i = 0; i < 3; i++)
        {
            yield return new WaitForSeconds(1f);
            TakeDamage(5f, true); // 🌟 เติม true เข้าไปเพื่อบอกว่าเป็นดาเมจจากไฟ
        }

        sr.color = Color.white;
        if (fireEffect != null) fireEffect.SetActive(false); // 🌟 ปิดไอคอนไฟเมื่อหมดเวลา
        isOnFire = false;
    }

    public void ApplyIce()
    {
        StartCoroutine(IceRoutine());
    }

    IEnumerator IceRoutine()
    {
        sr.color = Color.cyan;
        currentMoveSpeed = baseMoveSpeed * 0.5f;
        if (iceEffect != null) iceEffect.SetActive(true); // 🌟 เปิดไอคอนน้ำแข็ง

        yield return new WaitForSeconds(2f);

        currentMoveSpeed = baseMoveSpeed;
        if (!isOnFire) sr.color = Color.white;
        if (iceEffect != null) iceEffect.SetActive(false); // 🌟 ปิดไอคอนน้ำแข็ง
    }

    void Die()
    {
        isDead = true; // 🌟 ล็อคไว้เลยว่าตายแล้วนะ

        FindFirstObjectByType<WaveSpawner>().OnEnemyDied();
        Destroy(gameObject);
    }

    // 🌟 ฟังก์ชันทำดาเมจเมื่อสัมผัสผู้เล่น
    void OnCollisionStay2D(Collision2D collision)
    {
        // ถ้าสิ่งที่ชนคือ Player และ คูลดาวน์โจมตีพร้อมแล้ว
        if (collision.gameObject.CompareTag("Player") && attackTimer <= 0)
        {
            PlayerHealth player = collision.gameObject.GetComponent<PlayerHealth>();
            if (player != null)
            {
                player.TakeDamage(damageToPlayer);
                attackTimer = attackRate; // รีเซ็ตคูลดาวน์ รอโจมตีรอบถัดไป
            }
        }
    }
}