using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game State")]
    public int currentLevel = 1;
    public int score = 0;
    public int lives = 3;

    [Header("Pellets")]
    public int totalPellets = 0;
    public int pelletsRemaining = 0;

    [Header("UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;

    [Header("Pacman")]
    // We only need the transform to reset his position
    private Transform pacmanTransform;
    private Vector3 pacmanStartPosition;

    private void Awake()
    {
        // Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void Start()
    {
        // Handles the case where you hit Play from a level scene
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name.StartsWith("Level"))
        {
            if (scene.name == "Level1") currentLevel = 1;
            else if (scene.name == "Level2") currentLevel = 2;
            else if (scene.name == "Level3") currentLevel = 3;

            CacheUIReferences();
            CachePacmanReference();
            CountPellets();
        }
        else
        {
            scoreText = null;
            livesText = null;
            pacmanTransform = null;
        }

        UpdateUI();
    }

    private void CacheUIReferences()
    {
        if (scoreText == null)
        {
            GameObject scoreObj = GameObject.Find("ScoreText");
            if (scoreObj != null)
                scoreText = scoreObj.GetComponent<TextMeshProUGUI>();
        }

        if (livesText == null)
        {
            GameObject livesObj = GameObject.Find("LivesText");
            if (livesObj != null)
                livesText = livesObj.GetComponent<TextMeshProUGUI>();
        }
    }

    private void CachePacmanReference()
    {
        // Find Pacman by tag (your pellets use CompareTag("Player"), so Pacman should be tagged Player)
        GameObject pacObj = GameObject.FindGameObjectWithTag("Player");
        if (pacObj != null)
        {
            pacmanTransform = pacObj.transform;
            pacmanStartPosition = pacmanTransform.position;
        }
        else
        {
            pacmanTransform = null;
        }
    }

    private void CountPellets()
    {
        Pellet[] pellets = FindObjectsOfType<Pellet>();
        totalPellets = pellets.Length;
        pelletsRemaining = totalPellets;

        Debug.Log("Pellets at start: " + totalPellets);
    }

    // ===========================
    //  Public API used by others
    // ===========================

    public void PelletEaten()
    {
        score += 10;
        pelletsRemaining--;

        UpdateUI();

        if (pelletsRemaining <= 0)
        {
            Debug.Log("LEVEL COMPLETE!");
            LoadWin();
        }
    }

    // Called by GhostMovement when Pacman is caught
    public void OnPacmanCaught()
    {
        lives--;

        // Send Pacman back to his starting position (ghosts stay where they are)
        if (pacmanTransform != null)
        {
            pacmanTransform.position = pacmanStartPosition;
        }

        UpdateUI();

        if (lives <= 0)
        {
            LoadGameOver();
        }
    }

    public void ResetGameState()
    {
        score = 0;
        lives = 3;
        totalPellets = 0;
        pelletsRemaining = 0;
    }

    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;

        if (livesText != null)
            livesText.text = "Lives: " + lives;
    }

    // ===========================
    //  Scene loading helpers
    // ===========================

    public void LoadMainMenu()
    {
        ResetGameState();
        SceneManager.LoadScene("MainMenu");
    }

    public void LoadLevel1()
    {
        ResetGameState();
        SceneManager.LoadScene("Level1");
    }

    public void LoadLevel2()
    {
        ResetGameState();
        SceneManager.LoadScene("Level2");
    }

    public void LoadLevel3()
    {
        ResetGameState();
        SceneManager.LoadScene("Level3");
    }

    // Used by Game Over "Restart" button / retry logic
    public void RestartCurrentLevel()
    {
        ResetGameState();
        SceneManager.LoadScene("Level" + currentLevel);
    }

    public void LoadGameOver()
    {
        SceneManager.LoadScene("GameOver");
    }

    public void LoadWin()
    {
        SceneManager.LoadScene("Win");
    }

    public void LoadHelp()
    {
        SceneManager.LoadScene("Help");
    }

    public void QuitGame()
    {
        Application.Quit();
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    // ===========================
    //  Legacy wrapper for UIButtonStartLevel
    // ===========================

    public void StartLevel()
    {
        // Default to Level1
        LoadLevel1();
    }

    public void StartLevel(int levelNumber)
    {
        ResetGameState();
        SceneManager.LoadScene("Level" + levelNumber);
    }
}
