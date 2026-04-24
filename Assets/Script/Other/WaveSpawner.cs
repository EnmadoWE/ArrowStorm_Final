using System.Collections;
using UnityEngine;
using TMPro;

public class WaveSpawner : MonoBehaviour
{
    [System.Serializable]
    public class Wave
    {
        public int enemyCount;
        public float spawnRate;
        // 🌟 เปลี่ยนจากตัวเดียว เป็น Array เพื่อใส่ศัตรูได้หลายแบบในเวฟเดียว
        public GameObject[] allowedEnemyPrefabs;
    }

    public Wave[] waves;
    public Transform[] spawnPoints;
    public TextMeshProUGUI waveTextUI;

    private int currentWaveIndex = 0;
    private int enemiesAlive = 0;
    private bool isSpawning = false;
    private bool isWaiting = false;

    void Start()
    {
        UpdateWaveText(); // 🌟 อัปเดตข้อความตั้งแต่เริ่มเกม
        if (waves.Length > 0) StartCoroutine(SpawnWave());
    }

    void Update()
    {
        if (enemiesAlive <= 0 && !isSpawning && !isWaiting && currentWaveIndex < waves.Length)
        {
            WaveCompleted();
        }
    }

    IEnumerator SpawnWave()
    {
        isWaiting = false;
        isSpawning = true;
        Wave currentWave = waves[currentWaveIndex];

        for (int i = 0; i < currentWave.enemyCount; i++)
        {
            // 🌟 สุ่มเลือกศัตรู 1 รูปแบบ จากรายชื่อที่อนุญาตให้เกิดในเวฟนี้
            if (currentWave.allowedEnemyPrefabs.Length > 0)
            {
                int randomIndex = Random.Range(0, currentWave.allowedEnemyPrefabs.Length);
                GameObject enemyToSpawn = currentWave.allowedEnemyPrefabs[randomIndex];
                SpawnSingleEnemy(enemyToSpawn);
            }

            yield return new WaitForSeconds(1f / currentWave.spawnRate);
        }

        isSpawning = false;
    }

    void SpawnSingleEnemy(GameObject enemyToSpawn)
    {
        Transform randomPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
        Instantiate(enemyToSpawn, randomPoint.position, Quaternion.identity);
        enemiesAlive++;
    }

    public void OnEnemyDied()
    {
        enemiesAlive--;
    }

    void WaveCompleted()
    {
        isWaiting = true;
        currentWaveIndex++;

        UpdateWaveText(); // 🌟 3. อัปเดตข้อความเมื่อขึ้นเวฟใหม่

        if (currentWaveIndex < waves.Length)
        {
            StartCoroutine(EpicWaveClearRoutine());
        }
        else
        {
            waveTextUI.text = "YOU WIN!"; // ชนะแล้ว!

            // 🌟 เพิ่มบรรทัดนี้: เรียกใช้ฟังก์ชัน GameWin จาก GameManager
            FindFirstObjectByType<GameManager>().GameWin();
        }
    }

    // 🌟 สร้างฟังก์ชันเล็กๆ ไว้เปลี่ยนตัวหนังสือ
    void UpdateWaveText()
    {
        if (waveTextUI != null && currentWaveIndex < waves.Length)
        {
            waveTextUI.text = "WAVE: " + (currentWaveIndex + 1);
        }
    }

    // 🌟 โค้ดสร้างสโลว์โมชัน
    IEnumerator EpicWaveClearRoutine()
    {
        // 1. ลดความเร็วเกมลงเหลือ 20% (Slow-mo)
        Time.timeScale = 0.2f;

        // 2. ให้กล้องสั่นเบาๆ แบบเท่ๆ
        if (CameraShake.Instance != null) CameraShake.Instance.Shake(1f, 0.1f);

        // 3. รอในโหมดสโลว์โมชันเป็นเวลา 1.5 วินาที (เวลาจริง)
        yield return new WaitForSecondsRealtime(1.5f);

        // 4. ดึงหน้าต่างเลือกสกิลขึ้นมา (ฟังก์ชัน TriggerSkillDraft จะไปหยุดเวลา 0f ให้เอง)
        FindFirstObjectByType<SkillManager>().TriggerSkillDraft();
    }

    public void StartNextWave()
    {
        StartCoroutine(SpawnWave());
    }
}