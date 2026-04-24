using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 3f;
    public float rotationOffset = 0f;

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

        transform.rotation = Quaternion.Euler(0, 0, angle + rotationOffset);

        GetComponent<Rigidbody2D>().linearVelocity = direction * speed;
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // 🌟 1. เช็กกำแพง: ถ้าชนสิ่งที่แปะป้าย Wall ให้ลูกธนูพังทิ้งทันที
        if (other.CompareTag("Wall"))
        {
            Destroy(gameObject);
            return; // สั่ง return เพื่อให้ออกจากฟังก์ชันนี้ไปเลย ไม่ต้องไปเช็ก Enemy ต่อ
        }

        if (other.CompareTag("Enemy"))
        {
            EnemyMelee melee = other.GetComponent<EnemyMelee>();
            EnemyShooter shooter = other.GetComponent<EnemyShooter>();

            if (melee != null)
            {
                melee.TakeDamage(damage);
                if (hasFire) melee.ApplyFire();
                if (hasIce) melee.ApplyIce();
            }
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