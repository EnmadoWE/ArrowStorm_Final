using UnityEngine;
using UnityEngine.SceneManagement; // 🌟 ต้องมีเพื่อสั่งโหลดฉากใหม่

public class GameOverManager : MonoBehaviour
{
    public GameObject gameOverPanel;

    public void ShowGameOver()
    {
        gameOverPanel.SetActive(true); // เปิดหน้าจอ
    }

    // ฟังก์ชันนี้จะเอาไปใส่ที่ปุ่ม Restart
    public void RestartGame()
    {
        Time.timeScale = 1f; // ต้องรีเซ็ตเวลากลับเป็น 1 ก่อนโหลดใหม่
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // โหลดฉากเดิมซ้ำ
    }
}