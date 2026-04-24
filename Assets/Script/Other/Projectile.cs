using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 3f;

    private float damage;
    private bool canPierce;
    private bool hasFire;
    private bool hasIce;

    public void Setup(Vector2 direction, float dmg, bool pierce, bool fire, bool ice)
    {
        damage = dmg;
        canPierce = pierce;
        hasFire = fire;
        hasIce = ice;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
        GetComponent<Rigidbody2D>().linearVelocity = direction * speed;
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            // 🌟 ลองดึงคอมโพเนนต์มาทั้ง 2 แบบ
            EnemyMelee melee = other.GetComponent<EnemyMelee>();
            EnemyShooter shooter = other.GetComponent<EnemyShooter>();

            // ถ้าเป็นตัวเดินชน
            if (melee != null)
            {
                melee.TakeDamage(damage);
                if (hasFire) melee.ApplyFire();
                if (hasIce) melee.ApplyIce();
            }
            // ถ้าเป็นตัวยิงไกล
            else if (shooter != null)
            {
                shooter.TakeDamage(damage);
                if (hasFire) shooter.ApplyFire();
                if (hasIce) shooter.ApplyIce();
            }

            if (!canPierce) Destroy(gameObject);
        }
    }
}