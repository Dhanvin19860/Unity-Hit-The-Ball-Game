using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private float gameTime = 120f;
    [SerializeField] private EndPanel endPanel;

    private float timer;
    private bool gameStarted = false;
    private bool gameOver = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        timer = gameTime;
        Time.timeScale = 0f;
    }

    private void Update()
    {
        if (!gameStarted || gameOver)
            return;

        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            timer = 0;
            gameOver = true;

            int red = SpawnerManager.Instance.GetDestroyedRed();
            int green = SpawnerManager.Instance.GetDestroyedGreen();
            int blue = SpawnerManager.Instance.GetDestroyedBlue();

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            endPanel.ShowEndScreen(red, green, blue);
            Time.timeScale = 0f;

            Debug.Log("Game Over!");
        }
    }

    public void StartGame()
    {
        if (gameStarted)
            return;

        gameStarted = true;
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("Game Started!");
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public float GetTime()
    {
        return timer;
    }

    public bool IsGameOver()
    {
        return gameOver;
    }
}