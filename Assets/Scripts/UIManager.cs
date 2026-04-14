using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class UIManager : MonoBehaviour
{
    [Header("HUD")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;
    public TextMeshProUGUI timerText;
    public Button pauseButton;
    public Button quitButton;
    public GameObject hudPanel;

    [Header("Main Menu")]
    public GameObject mainMenuPanel;
    public TextMeshProUGUI controlsText;
    public Button startButton;

    [Header("Pause")]
    public GameObject pausePanel;
    public Button resumeButton;
    public Button quitFromPauseButton;

    [Header("Game Over")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI gameOverHighScoreText;
    public TextMeshProUGUI newHighScoreText;
    public Button restartButton;
    public Button quitFromGameOverButton;

    [Header("Score Popup")]
    public GameObject scorePopupPrefab;  // TextMeshPro floating text
    public Canvas worldCanvas;

    void Awake()
    {
        startButton.onClick.AddListener(() => GameManager.Instance.StartGame());
        pauseButton.onClick.AddListener(() => GameManager.Instance.TogglePause());
        resumeButton.onClick.AddListener(() => GameManager.Instance.TogglePause());
        restartButton.onClick.AddListener(() => GameManager.Instance.ResetGame());
        quitButton.onClick.AddListener(() => GameManager.Instance.QuitGame());
        quitFromPauseButton.onClick.AddListener(() => GameManager.Instance.QuitGame());
        quitFromGameOverButton.onClick.AddListener(() => GameManager.Instance.QuitGame());

        controlsText.text =
            "WASD / Arrow Keys — Move\n" +
            "E — Interact with station\n" +
            "Space — Pick up / Place ingredient\n" +
            "Escape — Pause";
    }

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        pausePanel.SetActive(false);
        gameOverPanel.SetActive(false);
        hudPanel.SetActive(false);
    }

    public void HideMainMenu()
    {
        mainMenuPanel.SetActive(false);
        hudPanel.SetActive(true);
    }

    public void ShowPause(bool show)
    {
        pausePanel.SetActive(show);
    }

    public void ShowGameOver(int score, int highScore, bool newHighScore)
    {
        gameOverPanel.SetActive(true);
        hudPanel.SetActive(false);
        finalScoreText.text = $"Score: {score}";
        gameOverHighScoreText.text = $"Best: {highScore}";
        newHighScoreText.gameObject.SetActive(newHighScore);
    }

    public void UpdateScore(int score, int highScore)
    {
        scoreText.text = $"Score: {score}";
        highScoreText.text = $"Best: {highScore}";
    }

    public void UpdateTimer(float seconds)
    {
        int m = Mathf.FloorToInt(seconds / 60f);
        int s = Mathf.FloorToInt(seconds % 60f);
        timerText.text = $"{m}:{s:D2}";

        // Flash red when under 30 seconds
        timerText.color = seconds <= 30f ? Color.red : Color.white;
    }

    // Spawns a floating score popup in world space near a window
    public void ShowScorePopup(int points, Vector3 worldPos)
    {
        if (scorePopupPrefab == null || worldCanvas == null) return;

        GameObject popup = Instantiate(scorePopupPrefab, worldCanvas.transform);
        var tmp = popup.GetComponent<TextMeshProUGUI>();
        if (tmp != null)
        {
            tmp.text = points >= 0 ? $"+{points}" : $"{points}";
            tmp.color = points >= 0 ? Color.green : Color.red;
        }

        // Convert world pos to canvas local pos
        Vector2 screenPos = Camera.main.WorldToScreenPoint(worldPos);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            worldCanvas.GetComponent<RectTransform>(), screenPos,
            worldCanvas.worldCamera, out Vector2 localPos);
        popup.GetComponent<RectTransform>().localPosition = localPos;

        StartCoroutine(AnimatePopup(popup));
    }

    private IEnumerator AnimatePopup(GameObject popup)
    {
        float duration = 2f;
        float elapsed = 0f;
        var rect = popup.GetComponent<RectTransform>();
        var tmp = popup.GetComponent<TextMeshProUGUI>();
        Vector3 startPos = rect.localPosition;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            rect.localPosition = startPos + Vector3.up * (80f * t);
            if (tmp != null)
            {
                Color c = tmp.color;
                c.a = 1f - t;
                tmp.color = c;
            }
            yield return null;
        }
        Destroy(popup);
    }
}
