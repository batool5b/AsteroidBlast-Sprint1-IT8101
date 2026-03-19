using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class HUD : MonoBehaviour
{
    [SerializeField] private ScoreManager m_scoreManager;

    private UIDocument m_uiDocument;
    private Label scoreLabel;
    private Label livesLabel;
    private VisualElement gameOverScreen;

    private Button retryBtn;
    private Button exitBtn;

    private void OnEnable()
    {
        m_uiDocument = GetComponent<UIDocument>();
        VisualElement root = m_uiDocument.rootVisualElement;

        scoreLabel = root.Q<Label>("ScoreValue");
        livesLabel = root.Q<Label>("LivesValue");
        gameOverScreen = root.Q<VisualElement>("GameOver");

        retryBtn = root.Q<Button>("RetryBtn");
        exitBtn = root.Q<Button>("ExitBtn");

        retryBtn.clicked += OnRetryClicked;
        exitBtn.clicked += OnExitClicked;

        GameEvent.Instance.OnGameOver += ShowGameOverScreen;
    }

    private void OnDisable()
    {
        GameEvent.Instance.OnGameOver -= ShowGameOverScreen;
        retryBtn.clicked -= OnRetryClicked;
        exitBtn.clicked -= OnExitClicked;
    }
    private void OnRetryClicked()
    {
        Time.timeScale = 1;
        m_scoreManager.ResetScore();
        gameOverScreen.AddToClassList("hidden");
    }

    private void OnExitClicked()
    {
        Application.Quit();
#if Unit_EDITOR
UnityEditor.EditorApplication.ExitPlaymode();
#endif
    }

    private void Update()
    {
        UpdateHUD();
    }

    private void UpdateHUD()
    {
        if (scoreLabel != null)
            scoreLabel.text = m_scoreManager.GetScore().ToString();

        if (livesLabel != null)
            livesLabel.text = m_scoreManager.CurrentLives.ToString();
    }

    private void ShowGameOverScreen()
    {
        if (gameOverScreen != null)
            gameOverScreen.RemoveFromClassList("hidden");
    }
}