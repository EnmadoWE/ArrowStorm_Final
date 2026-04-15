using UnityEngine;
using System.Collections;

public class EnemyMelee : MonoBehaviour
{
    [Header("Stats")]
    public float baseMoveSpeed = 3f;
    public float maxHealth = 30f;

    // 🌟 ตัวแปรใหม่สำหรับลากไอคอน Effect มาใส่
    [Header("Status Visuals")]
    public GameObject fireEffect;
    public GameObject iceEffect;

    private float currentHealth;
    private float currentMoveSpeed;
    private Transform playerTarget;
    private Rigidbody2D rb;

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
        if (playerTarget != null)
        {
            Vector2 direction = (playerTarget.position - transform.position).normalized;
            rb.MovePosition(rb.position + direction * currentMoveSpeed * Time.fixedDeltaTime);
        }
    }

    public void TakeDamage(float damageAmount)
    {
        currentHealth -= damageAmount;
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
            TakeDamage(5f);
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
        FindObjectOfType<WaveSpawner>().OnEnemyDied();
        Destroy(gameObject);
    }
}