using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 3f;

    private float damage;
    private bool canPierce;
    private bool hasFire;
    private bool hasIce;

    // 🌟 รับค่าสถานะต่างๆ มาจาก PlayerShooting
    public void Setup(Vector2 direction, float dmg, bool pierce, bool fire, bool ice)
    {
        damage = dmg;
        canPierce = pierce;
        hasFire = fire;
        hasIce = ice;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
        GetComponent<Rigidbody2D>().velocity = direction * speed;
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyMelee enemy = other.GetComponent<EnemyMelee>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                if (hasFire) enemy.ApplyFire(); // 🌟 สั่งจุดไฟ
                if (hasIce) enemy.ApplyIce();   // 🌟 สั่งแช่แข็ง
            }

            // 🌟 ถ้าทะลุไม่ได้ ถึงจะทำลายกระสุนทิ้ง (ถ้าทะลุได้ กระสุนจะวิ่งต่อไป)
            if (!canPierce)
            {
                Destroy(gameObject);
            }
        }
    }
}