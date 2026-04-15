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
        Vector2 directionToTarget = (target.position - firePoint.position).normalized;
        float baseAngle = Mathf.Atan2(directionToTarget.y, directionToTarget.x) * Mathf.Rad2Deg;
        float startAngle = baseAngle - (spreadAngle * (projectileCount - 1) / 2f);

        for (int i = 0; i < projectileCount; i++)
        {
            float currentAngle = startAngle + (spreadAngle * i);
            Vector2 fireDirection = new Vector2(Mathf.Cos(currentAngle * Mathf.Deg2Rad), Mathf.Sin(currentAngle * Mathf.Deg2Rad));

            GameObject bullet = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
            Projectile proj = bullet.GetComponent<Projectile>();

            // 🌟 ส่งค่าสเตตัสทั้งหมดไปให้กระสุน
            proj.Setup(fireDirection, baseDamage, canPierce, hasFireElement, hasIceElement);
        }
    }
}