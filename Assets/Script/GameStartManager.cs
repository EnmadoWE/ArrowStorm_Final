using UnityEngine;

public class GameStartManager : MonoBehaviour
{
    public GameObject startGamePanel;

    void Start()
    {
        // 🌟 1. ทันทีที่เข้าฉากมา ให้หยุดเวลาไว้ก่อน
        Time.timeScale = 0f;
    }

    public void PressStart()
    {
        // 🌟 2. เมื่อกดปุ่ม ให้เดินเวลาปกติ (1)
        Time.timeScale = 1f;

        // 🌟 3. ซ่อนหน้าต่างปุ่มเริ่มเกม
        startGamePanel.SetActive(false);

        Debug.Log("เริ่มเกมได้! ลุยยย");
    }
}