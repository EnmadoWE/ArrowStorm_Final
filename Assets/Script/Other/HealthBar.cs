using UnityEngine;
using UnityEngine.UI; // 🌟 ต้องมีบรรทัดนี้เพื่อจัดการ UI

public class HealthBar : MonoBehaviour
{
    public Image fillImage; // ช่องสำหรับลาก HealthBarFill มาใส่

    // ฟังก์ชันนี้จะถูกเรียกตอนเลือดลดหรือเพิ่ม
    public void UpdateHealth(float currentHealth, float maxHealth)
    {
        // คำนวณเป็นเปอร์เซ็นต์ (0 ถึง 1)
        fillImage.fillAmount = currentHealth / maxHealth;
    }
}