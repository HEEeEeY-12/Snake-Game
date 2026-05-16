using TMPro;

using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreText;
    private Snake snake;
    private GameManager gameManager;
    private Settings settings;

    private void Awake()
    {
        snake = FindFirstObjectByType<Snake>();
        gameManager = FindFirstObjectByType<GameManager>();
        settings = FindFirstObjectByType<Settings>(FindObjectsInactive.Include);
    }

    private void OnEnable()
    {
        snake.onGameOver += SetupGameOverScreen;
    }

    private void Start()
    {
        gameObject.SetActive(false);   
    }
    private void SetupGameOverScreen()
    {
        scoreText.text = gameManager.ScoreTextUpdate();
        gameObject.SetActive(true);
    }

    public void RestartTheGame()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void ExitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void SetupSetting()
    {
        gameObject.SetActive(false);
        settings.SetupSettingScreen(false);

    }
}
