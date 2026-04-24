using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public Rigidbody2D rb;

    [Header("Dash Settings")]
    public float dashSpeed = 15f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1.5f;

    [Header("Audio")]
    public AudioClip dashSound;
    public AudioSource walkAudioSource;

    private AudioSource audioSource;
    private float walkTimer; // 🌟 3. ตัวจับเวลาเสียงเดิน

    private Vector2 moveInput;
    private bool isDashing;
    private float dashCooldownTimer;
    public bool IsMoving => moveInput.magnitude > 0.1f;

    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (isDashing) return;

        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");
        moveInput = moveInput.normalized;

        if (moveInput.x != 0 || moveInput.y != 0)
        {
            anim.SetFloat("LookX", moveInput.x);
            anim.SetFloat("LookY", moveInput.y);
        }

        anim.SetBool("IsMoving", IsMoving);

        // 🌟 --- ระบบเปิด/ปิด เสียงเดินไฟล์ยาว ---
        if (IsMoving)
        {
            // ถ้ากำลังเดิน และ ลำโพงยังไม่ได้เปิด ให้เปิด (Play)
            if (walkAudioSource != null && !walkAudioSource.isPlaying)
            {
                walkAudioSource.Play();
            }
        }
        else
        {
            // ถ้าหยุดเดิน และ ลำโพงยังเปิดอยู่ ให้ปิด (Stop)
            if (walkAudioSource != null && walkAudioSource.isPlaying)
            {
                walkAudioSource.Stop();
            }
        }
        // 🌟 ----------------------

        if (Input.GetKeyDown(KeyCode.Space) && dashCooldownTimer <= 0)
        {
            StartCoroutine(PerformDash());
        }

        if (dashCooldownTimer > 0) dashCooldownTimer -= Time.deltaTime;
    }

    void FixedUpdate()
    {
        if (isDashing) return;
        rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }

    System.Collections.IEnumerator PerformDash()
    {
        isDashing = true;
        anim.SetBool("IsDashing", true);

        audioSource.pitch = 1f; // 🌟 คืนค่า Pitch เป็นปกติก่อนเล่นเสียง Dash

        // สั่งเล่นเสียง Dash ทันทีที่กดพุ่งตัว
        if (dashSound != null)
        {
            audioSource.PlayOneShot(dashSound);
        }

        dashCooldownTimer = dashCooldown;

        Vector2 dashDir = moveInput.magnitude > 0 ? moveInput : Vector2.right;
        rb.linearVelocity = dashDir * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

        rb.linearVelocity = Vector2.zero;

        isDashing = false;
        anim.SetBool("IsDashing", false);
    }
}