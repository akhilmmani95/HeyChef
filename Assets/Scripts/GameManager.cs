using UnityEngine;
using System.Collections.Generic;

public enum GameState { MainMenu, Playing, Paused, GameOver }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Settings")]
    public float gameDuration = 180f;
    public IngredientData[] AllIngredientData;

    [Header("References")]
    public OrderManager orderManager;
    public UIManager uiManager;
    public PlayerController player;

    // State
    public GameState State { get; private set; } = GameState.MainMenu;
    public float TimeRemaining { get; private set; }
    public int Score { get; private set; }
    public int HighScore { get; private set; }

    private const string HIGH_SCORE_KEY = "YesChefHighScore";

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        HighScore = PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0);
    }

    void Start()
    {
        uiManager.ShowMainMenu();
    }

    public void StartGame()
    {
        Score = 0;
        TimeRemaining = gameDuration;
        State = GameState.Playing;
        player.enabled = true;
        orderManager.StartGame();
        uiManager.HideMainMenu();
        uiManager.UpdateScore(Score, HighScore);
    }

    void Update()
    {
        if (State != GameState.Playing) return;

        TimeRemaining -= Time.deltaTime;
        uiManager.UpdateTimer(TimeRemaining);

        if (TimeRemaining <= 0f)
        {
            TimeRemaining = 0f;
            EndGame();
        }
    }

    public void AddScore(int points)
    {
        Score = Mathf.Max(0, Score + points);
        uiManager.UpdateScore(Score, HighScore);
    }

    public void EndGame()
    {
        State = GameState.GameOver;
        orderManager.StopGame();
        player.enabled = false;

        bool newHighScore = false;
        if (Score > HighScore)
        {
            HighScore = Score;
            PlayerPrefs.SetInt(HIGH_SCORE_KEY, HighScore);
            PlayerPrefs.Save();
            newHighScore = true;
        }

        uiManager.ShowGameOver(Score, HighScore, newHighScore);
    }

    public void ResetGame()
    {
        orderManager.ResetGame();
        player.DropIngredient();
        State = GameState.MainMenu;
        uiManager.ShowMainMenu();
    }

    public void TogglePause()
    {
        if (State == GameState.Playing)
        {
            State = GameState.Paused;
            Time.timeScale = 0f;
            uiManager.ShowPause(true);
        }
        else if (State == GameState.Paused)
        {
            State = GameState.Playing;
            Time.timeScale = 1f;
            uiManager.ShowPause(false);
        }
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public IngredientData GetIngredientData(IngredientType type)
    {
        if (AllIngredientData == null || AllIngredientData.Length == 0)
        {
            Debug.LogError("[GameManager] AllIngredientData is empty! Assign all 3 IngredientData assets in the Inspector.");
            return null;
        }
        foreach (var data in AllIngredientData)
            if (data != null && data.ingredientType == type) return data;
        Debug.LogError($"[GameManager] No IngredientData found for type: {type}");
        return null;
    }
}
