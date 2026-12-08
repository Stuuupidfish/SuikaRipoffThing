using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Start is called before the first frame update
    public static GameManager Instance { get; private set; }
    public int Score { get; private set; }
    public int HighScore { get; private set; }
    public event EventHandler OnScoreUpdateAction;
    public event EventHandler OnHighScoreUpdateAction;
    [SerializeField] private GameObject cam;
    public bool IsGameOver { get; private set; } = false;
    public event EventHandler OnGameOverAction;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }
    void Start()
    {
        Score = 0;
        LoadGameData();
        MusicManager.Instance.LinkButton();
    }
    public void GameOver()
    {
        IsGameOver = true;
        OnGameOverAction?.Invoke(this, EventArgs.Empty);
    }
    private void OnDestroy()
    {
        SaveGameData();
    }
    private void SaveGameData()
    {
        GameData gameData = GameData.Instance;
        if (gameData != null)
        {
            gameData.HighScore = HighScore;
        }
        else
        {
            Debug.LogError("GameData instance not found!");
        }
    }
    private void LoadGameData()
    {
        GameData gameData = GameData.Instance;
        if (gameData != null)
        {
            HighScore = gameData.HighScore;
            OnHighScoreUpdateAction?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            Debug.LogError("GameData instance not found!");
            HighScore = 0;
            OnHighScoreUpdateAction?.Invoke(this, EventArgs.Empty);
        }
    }
    public void UpdateScore(Sphere sphere)
    {
        Score += sphere.Points;
        OnScoreUpdateAction?.Invoke(this, EventArgs.Empty);
        UpdateHighScore();
    }
    public void UpdateHighScore()
    {
        if (Score > HighScore)
        {
            HighScore = Score;
            OnHighScoreUpdateAction?.Invoke(this, EventArgs.Empty);
        }
    }
    public void Restart()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }
}
