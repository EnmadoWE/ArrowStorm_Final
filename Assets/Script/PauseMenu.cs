using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    // ตัวแปรเช็กว่าตอนนี้เกมหยุดอยู่ไหม (เป็น static เพื่อให้สคริปต์อื่นดึงไปเช็กได้ง่ายๆ)
    public static bool GameIsPaused = false;

    // ช่องสำหรับลากหน้าต่าง Panel มาใส่
    public GameObject pauseMenuUI;

    void Update()
    {
        // ตรวจจับการกดปุ่ม ESC
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (GameIsPaused)
            {
                Resume(); // ถ้าหยุดอยู่ ให้กลับเข้าเกม
            }
            else
            {
                Pause(); // ถ้าเล่นอยู่ ให้หยุดเกม
            }
        }
    }

    // 🌟 ฟังก์ชันกลับเข้าสู่เกม
    public void Resume()
    {
        pauseMenuUI.SetActive(false); // ปิดหน้าต่างเมนู
        Time.timeScale = 1f;          // 🌟 ให้เวลาเดินปกติ (ความเร็ว 1 เท่า)
        GameIsPaused = false;         // อัปเดตสถานะ
    }

    // 🌟 ฟังก์ชันหยุดเกม
    void Pause()
    {
        pauseMenuUI.SetActive(true);  // เปิดหน้าต่างเมนู
        Time.timeScale = 0f;          // 🌟 แช่แข็งเวลา (ความเร็ว 0) ศัตรูและกระสุนจะหยุดนิ่ง!
        GameIsPaused = true;          // อัปเดตสถานะ
    }

    // 🌟 ฟังก์ชันออกจากเกม
    public void QuitGame()
    {
        Debug.Log("กำลังปิดเกม..."); // พิมพ์บอกใน Console เพราะใน Editor มันจะไม่ปิดโปรแกรมให้ดูครับ
        Application.Quit();          // คำสั่งปิดเกม (จะทำงานจริงๆ ตอนบิลด์เป็นไฟล์ .exe หรือ .apk แล้ว)
    }
}