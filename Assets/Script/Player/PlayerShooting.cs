using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    public PlayerController playerController;
    public GameObject projectilePrefab;
    public Transform firePoint;

    [Header("Stats")]
    public float fireRate = 1f;
    public float range = 10f;
    public float baseDamage = 10f; // 🌟 เพิ่มตัวแปร Damage พื้นฐาน

    [Header("Multishot Settings")]
    public int projectileCount = 1;
    public float spreadAngle = 15f;

    // 🌟 ตัวแปรเก็บสถานะสกิลพิเศษ
    [Header("Special Skills")]
    public bool canPierce = false;
    public bool hasFireElement = false;
    public bool hasIceElement = false;

    private float fireTimer;
    private Animator anim;

    void Start() // ถ้าไม่มีฟังก์ชันนี้ ให้พิมพ์เพิ่มเข้าไปได้เลยครับ
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (!playerController.IsMoving)
        {
            fireTimer -= Time.deltaTime;
            if (fireTimer <= 0)
            {
                Transform target = FindClosestEnemy();
                if (target != null)
                {
                    Shoot(target);
                    fireTimer = 1f / fireRate;
                }
            }
        }
    }

    Transform FindClosestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Transform closest = null;
        float minDist = range;
        foreach (GameObject enemy in enemies)
        {
            float dist = Vector2.Distance(transform.position, enemy.transform.position);
            if (dist < minDist) { minDist = dist; closest = enemy.transform; }
        }
        return closest;
    }

    void Shoot(Transform target)
    {


        // 1. หาทิศทางจากจุดยิง พุ่งตรงไปยังศัตรู
        Vector2 shootDirection = (target.position - firePoint.position).normalized;

        // สั่งให้ตัวละครหันหน้าไปทิศทางเดียวกับศัตรูทันที
        anim.SetFloat("LookX", shootDirection.x);
        anim.SetFloat("LookY", shootDirection.y);

        // ลั่นไกสั่งให้เล่นท่าโจมตี
        anim.SetTrigger("AttackTrigger");

        // 2. หา "เวกเตอร์ตั้งฉาก" เพื่อใช้ขยับจุดเกิดกระสุนไปด้านข้าง (ซ้าย-ขวา)
        Vector2 perpendicularDir = new Vector2(-shootDirection.y, shootDirection.x);

        // 3. ตั้งค่าระยะห่างระหว่างลูกธนูแต่ละดอก
        float spacing = 0.3f;

        // 4. คำนวณจุดเริ่มต้น เพื่อให้กลุ่มลูกธนูทั้งหมดอยู่กึ่งกลางพอดี
        float startOffset = -((projectileCount - 1) * spacing) / 2f;

        // 5. วนลูปเสกกระสุนตามจำนวนที่มี
        for (int i = 0; i < projectileCount; i++)
        {
            float currentOffset = startOffset + (i * spacing);

            // เอาจุดยิงตรงกลาง มาบวกกับระยะขยับด้านข้าง
            Vector2 spawnPos = (Vector2)firePoint.position + (perpendicularDir * currentOffset);

            // เสกกระสุนออกมาที่ตำแหน่งใหม่ (ใช้ projectilePrefab ตามที่คุณตั้งตัวแปรไว้ด้านบน)
            GameObject arrow = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);

            // สั่งให้กระสุนพุ่งไป
            arrow.GetComponent<Projectile>().Setup(shootDirection, baseDamage, canPierce, hasFireElement, hasIceElement);
        }
    }
}