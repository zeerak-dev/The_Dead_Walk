using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

[System.Serializable]
public class Wave
{
    public string waveName;
    public int runnerCount;
    public int bigZombieCount;
    public float spawnRate;
}

public class ZombieSpawnController : MonoBehaviour
{
    [Header("Wave Configuration")]
    public Wave[] waves;
    private int currentWaveIndex = 0;

    [Header("Setup")]
    public Transform[] spawnPoints;
    public GameObject runnerPrefab;
    public GameObject bigZombiePrefab;

    [Header("UI Screens")]
    public GameObject startScreen;
    public GameObject victoryScreen;
    public GameObject gameOverScreen;
    public TextMeshProUGUI waveText;

    [Header("Timers")]
    public float timeBetweenWaves = 5f;
    private float waveCountdown;

    private SpawnState state = SpawnState.COUNTING;
    private bool gameFinished = false;
    private bool gameStarted = false;

    // --- NEW: STATIC FLAG TO REMEMBER RESTART ---
    public static bool isRestarting = false;
    // --------------------------------------------

    public enum SpawnState { SPAWNING, WAITING, COUNTING };

    void Start()
    {
        // 1. Default setup (Pause game, show menu)
        Time.timeScale = 0f;
        gameStarted = false;

        if (startScreen != null) startScreen.SetActive(true);
        if (victoryScreen != null) victoryScreen.SetActive(false);
        if (gameOverScreen != null) gameOverScreen.SetActive(false);
        if (waveText != null) waveText.gameObject.SetActive(false);

        waveCountdown = timeBetweenWaves;

        // 2. CHECK: Are we restarting?
        if (isRestarting)
        {
            isRestarting = false; // Reset flag so next time we open the game normally
            OnPlayButtonPressed(); // Skip menu and start immediately
        }
    }

    void Update()
    {
        if (!gameStarted || gameFinished) return;

        if (state == SpawnState.WAITING)
        {
            if (!EnemyIsAlive())
            {
                WaveCompleted();
                return;
            }
            else
            {
                return;
            }
        }

        if (waveCountdown <= 0)
        {
            if (state != SpawnState.SPAWNING)
            {
                StartCoroutine(SpawnWave(waves[currentWaveIndex]));
            }
        }
        else
        {
            waveCountdown -= Time.deltaTime;
        }
    }

    // --- BUTTON FUNCTIONS ---

    public void OnPlayButtonPressed()
    {
        if (startScreen != null) startScreen.SetActive(false);
        if (waveText != null)
        {
            waveText.gameObject.SetActive(true);
            UpdateWaveUI();
        }

        gameStarted = true;
        Time.timeScale = 1f;
    }

    public void OnRestartButtonPressed()
    {
        // --- NEW: Set flag before reloading ---
        isRestarting = true;
        // --------------------------------------

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnQuitButtonPressed()
    {
        Debug.Log("Quitting Game...");
        Application.Quit();
    }

    // --- WIN / LOSE LOGIC ---

    void WinGame()
    {
        gameFinished = true;
        StopAllCoroutines();
        Time.timeScale = 0f;

        if (victoryScreen != null) victoryScreen.SetActive(true);

        EndGameCleanup();
    }

    public void LoseGame()
    {
        gameFinished = true;
        StopAllCoroutines();
        Time.timeScale = 0f;

        if (gameOverScreen != null) gameOverScreen.SetActive(true);

        EndGameCleanup();
    }

    void EndGameCleanup()
    {
        if (waveText != null) waveText.gameObject.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        this.enabled = false;
    }

    // --- WAVE LOGIC ---

    void UpdateWaveUI()
    {
        if (waveText != null)
        {
            waveText.text = "WAVE: " + (currentWaveIndex + 1) + " / " + waves.Length;
        }
    }

    void WaveCompleted()
    {
        if (currentWaveIndex + 1 >= waves.Length)
        {
            WinGame();
        }
        else
        {
            state = SpawnState.COUNTING;
            waveCountdown = timeBetweenWaves;
            currentWaveIndex++;
            UpdateWaveUI();
        }
    }

    bool EnemyIsAlive()
    {
        return GameObject.FindGameObjectWithTag("Zombie") != null;
    }

    IEnumerator SpawnWave(Wave _wave)
    {
        state = SpawnState.SPAWNING;

        for (int i = 0; i < _wave.runnerCount; i++)
        {
            if (gameFinished) yield break;
            SpawnEnemy(runnerPrefab);
            yield return new WaitForSeconds(_wave.spawnRate > 0 ? 1f / _wave.spawnRate : 1f);
        }

        for (int i = 0; i < _wave.bigZombieCount; i++)
        {
            if (gameFinished) yield break;
            SpawnEnemy(bigZombiePrefab);
            yield return new WaitForSeconds(_wave.spawnRate > 0 ? 1f / _wave.spawnRate : 1f);
        }

        state = SpawnState.WAITING;
        yield break;
    }

    void SpawnEnemy(GameObject _enemy)
    {
        if (spawnPoints.Length == 0) return;
        Transform _sp = spawnPoints[Random.Range(0, spawnPoints.Length)];
        Instantiate(_enemy, _sp.position, _sp.rotation);
    }
}