using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 7f;
    public float damage = 10f;
    public float lifetime = 3f; // อยู่บนจอ 3 วินาทีถ้าไม่ชนอะไรให้หายไป

    public void Setup(Vector2 direction)
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
        GetComponent<Rigidbody2D>().linearVelocity = direction * speed;
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // ถ้ากระสุนชนผู้เล่น
        if (other.CompareTag("Player"))
        {
            PlayerHealth player = other.GetComponent<PlayerHealth>();
            if (player != null) player.TakeDamage(damage);

            Destroy(gameObject); // ชนแล้วกระสุนแตก
        }
    }
}