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
        UpdateWaveText();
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

        UpdateWaveText();

        if (currentWaveIndex < waves.Length)
        {
            StartCoroutine(EpicWaveClearRoutine());
        }
        else
        {
            waveTextUI.text = "YOU WIN!";
            FindFirstObjectByType<GameManager>().GameWin();
        }
    }

    void UpdateWaveText()
    {
        if (waveTextUI != null && currentWaveIndex < waves.Length)
        {
            waveTextUI.text = "WAVE: " + (currentWaveIndex + 1);
        }
    }

    IEnumerator EpicWaveClearRoutine()
    {
        Time.timeScale = 0.2f;
        if (CameraShake.Instance != null) CameraShake.Instance.Shake(1f, 0.1f);
        yield return new WaitForSecondsRealtime(1.5f);
        FindFirstObjectByType<SkillManager>().TriggerSkillDraft();
    }

    public void StartNextWave()
    {
        StartCoroutine(SpawnWave());
    }
}