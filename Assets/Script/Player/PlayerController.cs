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

    private Vector2 moveInput;
    private bool isDashing;
    private float dashCooldownTimer;
    public bool IsMoving => moveInput.magnitude > 0.1f; // Property เช็กว่ากำลังเดินไหม

    // 🌟 1. ประกาศตัวแปรรับ Animator
    private Animator anim;

    void Start()
    {
        // 🌟 2. ดึงคอมโพเนนต์ Animator มาเตรียมรอไว้ตั้งแต่เริ่มเกม
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (isDashing) return;

        // 1. รับค่าการเคลื่อนที่ WASD
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");
        moveInput = moveInput.normalized;

        // 🌟 3. ระบบส่งค่าไปบอก Animator ให้หันหน้า
        // เช็กว่ามีการกดปุ่มทิศทางไหม (ถ้าปล่อยมือ ค่าจะเป็น 0)
        if (moveInput.x != 0 || moveInput.y != 0)
        {
            anim.SetFloat("LookX", moveInput.x);
            anim.SetFloat("LookY", moveInput.y);
        }

        anim.SetBool("IsMoving", IsMoving);

        // 2. ระบบ Dash (Spacebar)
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
        anim.SetBool("IsDashing", true); // 🌟 1. สั่งเปิดแอนิเมชัน Dash ทันทีที่เริ่มพุ่ง

        dashCooldownTimer = dashCooldown;

        Vector2 dashDir = moveInput.magnitude > 0 ? moveInput : Vector2.right;
        rb.linearVelocity = dashDir * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

        rb.linearVelocity = Vector2.zero;

        isDashing = false;
        anim.SetBool("IsDashing", false); // 🌟 2. สั่งปิดแอนิเมชัน Dash เมื่อพุ่งเสร็จ
    }
}