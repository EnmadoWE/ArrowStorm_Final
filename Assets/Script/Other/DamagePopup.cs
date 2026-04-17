using UnityEngine;
using TMPro; // อย่าลืมบรรทัดนี้

public class DamagePopup : MonoBehaviour
{
    public float moveSpeed = 2f; // ความเร็วในการลอยขึ้น
    public float disappearTimer = 1f; // เวลาที่แสดงผลก่อนจะเริ่มจาง

    private TextMeshPro textMesh;
    private Color textColor;

    void Awake()
    {
        textMesh = GetComponent<TextMeshPro>();
    }

    // ฟังก์ชันนี้จะถูกเรียกตอนเสกตัวเลขขึ้นมา
    public void Setup(float damageAmount, Color color)
    {
        textMesh.SetText(damageAmount.ToString());
        textColor = color;
        textMesh.color = textColor;
    }

    void Update()
    {
        // 1. ทำให้ลอยขึ้นด้านบน
        transform.position += Vector3.up * moveSpeed * Time.deltaTime;

        // 2. จับเวลาจางหาย
        disappearTimer -= Time.deltaTime;
        if (disappearTimer < 0)
        {
            float fadeSpeed = 3f; // ความเร็วในการจาง
            textColor.a -= fadeSpeed * Time.deltaTime;
            textMesh.color = textColor;

            // ถ้าจางจนมองไม่เห็นแล้ว ให้ทำลายทิ้ง
            if (textColor.a <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}