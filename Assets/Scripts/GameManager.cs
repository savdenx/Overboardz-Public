using System.Collections;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI gameOverScoreText;

    [Header("Effects")]
    [SerializeField] private ParticleSystem successEffectPrefab;
    [SerializeField] private AudioClip successSound;
    [SerializeField, Range(0f, 1f)] private float successSoundVolume = 0.8f;

    [Header("Item Spawning")]
    [SerializeField] private GameObject[] itemPrefabs;
    [SerializeField] private Transform spawnAreaCenter;
    [SerializeField] private Vector2 spawnAreaSize = new Vector2(3f, 3f);
    [SerializeField] private float spawnHeight = 5f;
    [SerializeField] private float spawnInterval = 3.4f;

    [Header("Difficulty")]
    [Tooltip("Minimum spawn interval it gradually shrinks to")]
    [SerializeField] private float minSpawnInterval = 0.9f;
    [Tooltip("Seconds since game start for the spawn interval to reach the minimum")]
    [SerializeField] private float difficultyRampDuration = 90f;

    [Header("Item Placement")]
    [Tooltip("Minimum X/Z distance to an already-landed item — prevents dropping a new one right on top of it")]
    [SerializeField] private float itemSpawnClearRadius = 1.5f;
    [Tooltip("How many attempts to find a free spot before dropping wherever")]
    [SerializeField] private int maxSpawnAttempts = 8;

    public int Score { get; private set; }
    public bool IsGameOver { get; private set; }

    public static bool SkipMainMenu;

    public float DifficultyProgress => Mathf.Clamp01((Time.time - startTime) / difficultyRampDuration);

    private float startTime;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        Time.timeScale = 1f;
    }

    public void StartGame()
    {
        startTime = Time.time;
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        while (!IsGameOver)
        {
            yield return new WaitForSeconds(GetCurrentSpawnInterval());
            if (IsGameOver) yield break;
            SpawnRandomItem();
        }
    }

    private float GetCurrentSpawnInterval()
    {
        return Mathf.Lerp(spawnInterval, minSpawnInterval, DifficultyProgress);
    }

    private void SpawnRandomItem()
    {
        if (itemPrefabs.Length == 0) return;

        Vector3 spawnPos = FindSpawnPosition();
        GameObject prefab = itemPrefabs[Random.Range(0, itemPrefabs.Length)];
        Quaternion spawnRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

        Instantiate(prefab, spawnPos, spawnRotation);
    }

    private Vector3 FindSpawnPosition()
    {
        Vector3 candidate = spawnAreaCenter.position;

        for (int attempt = 0; attempt < maxSpawnAttempts; attempt++)
        {
            float randomX = Random.Range(-spawnAreaSize.x / 2f, spawnAreaSize.x / 2f);
            float randomZ = Random.Range(-spawnAreaSize.y / 2f, spawnAreaSize.y / 2f);
            candidate = spawnAreaCenter.position + new Vector3(randomX, spawnHeight, randomZ);

            if (!IsPositionOccupied(candidate.x, candidate.z))
            {
                return candidate;
            }
        }

        return candidate;
    }

    private bool IsPositionOccupied(float x, float z)
    {
        FallingItem[] items = FindObjectsByType<FallingItem>(FindObjectsSortMode.None);
        foreach (FallingItem item in items)
        {
            Vector3 pos = item.transform.position;
            float dx = pos.x - x;
            float dz = pos.z - z;
            if (dx * dx + dz * dz < itemSpawnClearRadius * itemSpawnClearRadius)
            {
                return true;
            }
        }
        return false;
    }

    public void AddScore(int amount)
    {
        if (IsGameOver) return;
        Score += amount;
        scoreText.text = $"SCORE: {Score}";
    }

    public void SpawnSuccessEffect(Vector3 position)
    {
        if (successEffectPrefab != null)
        {
            Instantiate(successEffectPrefab, position, Quaternion.identity);
        }

        if (successSound != null)
        {
            AudioSource.PlayClipAtPoint(successSound, position, successSoundVolume);
        }
    }

    public void GameOver()
    {
        if (IsGameOver) return;
        IsGameOver = true;

        gameOverScoreText.text = $"Score: {Score}";
        gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }
}
