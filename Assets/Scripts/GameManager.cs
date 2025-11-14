using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public enum GameState
{
    Playing,
    Paused,
    GameOver
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game State")]
    public GameState gameState = GameState.Playing;

    [Header("Spawn Settings")]
    public GameObject prefab;
    public int maxSpawn = 10;
    public Vector2 spawnArea = new Vector2(50, 50);
    public float spawnInterval = 2f;
    public Material[] materials;

    [Header("UI")]
    public GameObject pauseMenu;
    public Button resumeButton;
    public Button quitButton;
    public GameObject startMenu;
    public Button startButton;

    [Header("Game Over")]
    public GameObject gameOverMenu;
    public GameObject winTitle;
    public GameObject loseTitle;

    public TextMeshProUGUI countDownText;

    private float spawnTimer = 0f;
    private List<GameObject> spawnedItems = new List<GameObject>();

    private bool gameStarted = false;
    public bool IsStated => gameStarted;
    private int countDownTimer = 120;
    private float countDownElapsed = 0f;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        resumeButton.onClick.AddListener(ResumeGame);
        quitButton.onClick.AddListener(QuitGame);
        startButton.onClick.AddListener(StartGame);

        startMenu.SetActive(true);
        pauseMenu.SetActive(false);
        gameOverMenu.SetActive(false);
        countDownText.text = countDownTimer.ToString();
    }

    private void Update()
    {
        HandlePauseInput();

        if (!gameStarted || gameState != GameState.Playing)
            return;

        HandleSpawning();
        HandleCountDown();
    }

    #region Countdown
    private void HandleCountDown()
    {
        countDownElapsed += Time.deltaTime;

        if (countDownElapsed >= 1f)
        {
            countDownTimer--;
            countDownText.text = countDownTimer.ToString();
            countDownElapsed = 0f;

            if (countDownTimer <= 0)
            {
                gameStarted = false;
                GameOver(false);
            }
        }
    }
    #endregion

    #region Spawning
    private void HandleSpawning()
    {
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            TrySpawnItem();
        }
    }

    private void TrySpawnItem()
    {
        if (spawnedItems.Count >= maxSpawn) return;

        float x = Random.Range(-spawnArea.x, spawnArea.x);
        float z = Random.Range(-spawnArea.y, spawnArea.y);
        float y = WaveManager.Instance.GetWaveHeightWeight(x, z);

        Vector3 spawnPos = new Vector3(x, y, z);

        GameObject obj = Instantiate(prefab, spawnPos, Quaternion.identity);

        CoinType randomType = (CoinType)Random.Range(0, 3);
        ItemObject item = obj.GetComponent<ItemObject>();
        item.coinType = randomType;

        Renderer rend = obj.GetComponentInChildren<Renderer>();
        if (rend != null && materials.Length >= 3)
        {
            rend.material = materials[(int)randomType];
        }

        spawnedItems.Add(obj);
    }

    public void RemoveItem(GameObject obj)
    {
        if (spawnedItems.Contains(obj))
            spawnedItems.Remove(obj);
    }
    #endregion

    #region Pause / Resume
    private void HandlePauseInput()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (gameState == GameState.Playing)
                PauseGame();
            else if (gameState == GameState.Paused)
                ResumeGame();
        }
    }

    public void StartGame()
    {
        gameStarted = true;
        startMenu.SetActive(false);
        gameState = GameState.Playing;
        Time.timeScale = 1f;
        spawnTimer = 0f;
        countDownTimer = 120;
        countDownText.text = countDownTimer.ToString();
        Debug.Log("Game Started!");
        AudioManager.Instance.Play("GameStart");
    }

    public void PauseGame()
    {
        gameState = GameState.Paused;
        Time.timeScale = 0f;
        pauseMenu.SetActive(true);
    }

    public void ResumeGame()
    {
        gameState = GameState.Playing;
        Time.timeScale = 1f;
        pauseMenu.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
    #endregion

    #region Game Over & Win
    public void GameOver(bool isWin)
    {
        if (gameState == GameState.GameOver) return;

        gameState = GameState.GameOver;
        Time.timeScale = 0f;
        gameOverMenu.SetActive(true);
        pauseMenu.SetActive(false);

        winTitle.SetActive(isWin);
        loseTitle.SetActive(!isWin);

        if (isWin)
            AudioManager.Instance.Play("GameWin");
        else
            AudioManager.Instance.Play("GameOver");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    #endregion
}
