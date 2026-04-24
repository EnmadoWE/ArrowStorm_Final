using UnityEngine;

public class GameStartManager : MonoBehaviour
{
    public GameObject startGamePanel;

    void Start()
    {
        Time.timeScale = 0f;
    }

    public void PressStart()
    {
        Time.timeScale = 1f;

        startGamePanel.SetActive(false);

        Debug.Log("เริ่มเกมได้! ลุยยย");
    }
}