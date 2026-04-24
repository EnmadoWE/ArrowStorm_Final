using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    public PlayerController playerController;
    public GameObject projectilePrefab;
    public Transform firePoint;

    [Header("Stats")]
    public float fireRate = 1f;
    public float range = 10f;
    public float baseDamage = 10f;

    [Header("Multishot Settings")]
    public int projectileCount = 1;
    public float spreadAngle = 15f;

    [Header("Special Skills")]
    public bool canPierce = false;
    public bool hasFireElement = false;
    public bool hasIceElement = false;

    [Header("Audio")]
    public AudioClip shootSound;
    private AudioSource audioSource;

    private float fireTimer;
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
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
        Vector2 shootDirection = (target.position - firePoint.position).normalized;

        anim.SetFloat("LookX", shootDirection.x);
        anim.SetFloat("LookY", shootDirection.y);
        anim.SetTrigger("AttackTrigger");

        if (shootSound != null)
        {
            audioSource.PlayOneShot(shootSound);
        }

        Vector2 perpendicularDir = new Vector2(-shootDirection.y, shootDirection.x);
        float spacing = 0.3f;
        float startOffset = -((projectileCount - 1) * spacing) / 2f;
        for (int i = 0; i < projectileCount; i++)
        {
            float currentOffset = startOffset + (i * spacing);
            Vector2 spawnPos = (Vector2)firePoint.position + (perpendicularDir * currentOffset);
            GameObject arrow = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
            arrow.GetComponent<Projectile>().Setup(shootDirection, baseDamage, canPierce, hasFireElement, hasIceElement);
        }
    }
}