using UnityEngine;
using UnityEngine.SceneManagement; // 🌟 ต้องมีบรรทัดนี้ เพื่อใช้คำสั่งโหลดฉาก (Restart)

public class GameManager : MonoBehaviour
{
    public GameObject winPanel; // ช่องสำหรับลาก WinPanel มาใส่

    // ฟังก์ชันนี้จะถูกเรียกตอนเรากำจัดศัตรูหมดทุกเวฟ
    public void GameWin()
    {
        winPanel.SetActive(true); // เปิดหน้าต่างชนะ
        Time.timeScale = 0f;      // แช่แข็งเวลาในเกม
    }

    // ฟังก์ชันสำหรับปุ่ม Restart
    public void RestartGame()
    {
        Time.timeScale = 1f; // 🌟 ต้องคืนค่าเวลาเป็น 1 ก่อนโหลดฉากใหม่ ไม่งั้นเกมจะค้าง

        // คำสั่งโหลดฉากปัจจุบันขึ้นมาใหม่ (รีเซ็ตเกม)
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // ฟังก์ชันสำหรับปุ่ม Quit
    public void QuitGame()
    {
        Debug.Log("กำลังปิดเกม...");
        Application.Quit();
    }
}