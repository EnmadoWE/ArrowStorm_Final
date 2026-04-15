using System.Collections;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [System.Serializable]
    public class Wave
    {
        public int enemyCount;
        public float spawnRate;
    }

    public Wave[] waves;
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;

    private int currentWaveIndex = 0;
    private int enemiesAlive = 0;
    private bool isSpawning = false;
    private bool isWaiting = false; // 🌟 เพิ่มตัวแปรนี้เพื่อล็อกกันการรันซ้ำ

    void Start()
    {
        if (waves.Length > 0)
        {
            StartCoroutine(SpawnWave());
        }
    }

    void Update()
    {
        // 🌟 เช็ก !isWaiting ด้วย เพื่อไม่ให้ Update เรียกซ้ำตอนกำลังนับถอยหลัง 2 วินาที
        if (enemiesAlive <= 0 && !isSpawning && !isWaiting && currentWaveIndex < waves.Length)
        {
            WaveCompleted();
        }
    }

    IEnumerator SpawnWave()
    {
        isWaiting = false; // 🌟 ปลดล็อกเมื่อเวฟใหม่เริ่มขึ้นจริงๆ
        isSpawning = true;
        Wave currentWave = waves[currentWaveIndex];

        for (int i = 0; i < currentWave.enemyCount; i++)
        {
            SpawnSingleEnemy();
            yield return new WaitForSeconds(1f / currentWave.spawnRate);
        }

        isSpawning = false;
    }

    void SpawnSingleEnemy()
    {
        Transform randomPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
        Instantiate(enemyPrefab, randomPoint.position, Quaternion.identity);
        enemiesAlive++;
    }

    public void OnEnemyDied()
    {
        enemiesAlive--;
    }

    void WaveCompleted()
    {
        isWaiting = true;
        Debug.Log("🎉 Wave " + (currentWaveIndex + 1) + " Cleared!");
        currentWaveIndex++;

        if (currentWaveIndex < waves.Length)
        {
            // 🌟 ลบโค้ด Invoke พัก 2 วินาทีออก แล้วใส่บรรทัดนี้แทน
            FindObjectOfType<SkillManager>().TriggerSkillDraft();
        }
        else
        {
            Debug.Log("🏆 YOU WIN THE GAME!");
        }
    }

    // 🌟 เปลี่ยน StartNextWave จาก Private เป็น Public เพื่อให้ SkillManager สั่งเริ่มเวฟได้
    public void StartNextWave()
    {
        StartCoroutine(SpawnWave());
    }
}