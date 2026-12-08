using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
public class UI : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI endScoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;
    private GameManager gameManager;
    [SerializeField] private GameObject gameOver;
    [SerializeField] private List<GameObject> displayObjects;

    [SerializeField] private TextMeshProUGUI musicText;
    [SerializeField] private TextMeshProUGUI soundText;

    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private GameObject panel1;
    [SerializeField] private GameObject panel2;
    private void Start()
    {
        HideTutorialPanel();

        gameManager = FindObjectOfType<GameManager>();
        scoreText.text = "Score:" + gameManager.Score.ToString();
        highScoreText.text = "High Score:" + gameManager.HighScore.ToString();
        gameOver.SetActive(false);

        MusicManager.Instance.OnMusicMuteAction += MusicManager_OnMusicMuteAction;
        MusicManager.Instance.OnMusicUnmuteAction += MusicManager_OnMusicUnmuteAction;
        SoundManager.Instance.OnSoundMuteAction += SoundManager_OnSoundMuteAction;
        SoundManager.Instance.OnSoundUnmuteAction += SoundManager_OnSoundUnmuteAction;

        SetMusicText(GameData.Instance.MusicEnabled);

        GameManager.Instance.OnScoreUpdateAction += GameManager_OnScoreUpdateAction;
        GameManager.Instance.OnHighScoreUpdateAction += GameManager_OnHighScoreUpdateAction;
        GameManager.Instance.OnGameOverAction += GameManager_OnGameOverAction;
        SphereController.Instance.OnNextBallSetAction += SphereController_OnNextBallSetAction;
        UpdateNextBallDisplay();
    }
    private void OnDestroy()
    {
        MusicManager.Instance.OnMusicMuteAction -= MusicManager_OnMusicMuteAction;
        MusicManager.Instance.OnMusicUnmuteAction -= MusicManager_OnMusicUnmuteAction;
        SoundManager.Instance.OnSoundMuteAction -= SoundManager_OnSoundMuteAction;
        SoundManager.Instance.OnSoundUnmuteAction -= SoundManager_OnSoundUnmuteAction;

        GameManager.Instance.OnScoreUpdateAction -= GameManager_OnScoreUpdateAction;
        GameManager.Instance.OnHighScoreUpdateAction -= GameManager_OnHighScoreUpdateAction;
        GameManager.Instance.OnGameOverAction -= GameManager_OnGameOverAction;
    
        SphereController.Instance.OnNextBallSetAction -= SphereController_OnNextBallSetAction;
    }
    private void GameManager_OnGameOverAction(object sender, EventArgs e)
    {
        gameOver.SetActive(true);
        endScoreText.text = "Score:" + gameManager.Score.ToString();
    }
    private void SphereController_OnNextBallSetAction(object sender, System.EventArgs e)
    {
        UpdateNextBallDisplay();
    }

    private void UpdateNextBallDisplay()
    {
        int nextBallId = SphereController.Instance.NextBall + 1;
        foreach (GameObject obj in displayObjects)
        {
            Sphere sphere = obj.GetComponent<Sphere>();
            if (sphere.Id == nextBallId)
            {
                obj.SetActive(true);
            }
            else
            {
                obj.SetActive(false);
            }
        }
    }
    private void GameManager_OnScoreUpdateAction(object sender, EventArgs e)
    {
        scoreText.text = "Score:" + gameManager.Score.ToString();
    }
    private void GameManager_OnHighScoreUpdateAction(object sender, EventArgs e)
    {
        highScoreText.text = "High Score:" + gameManager.HighScore.ToString();
    }
    private void SetMusicText(bool isEnabled)
    {
        musicText.text = isEnabled ? " MUSIC: ON" : " MUSIC: OFF";
    }
    private void MusicManager_OnMusicMuteAction(object sender, EventArgs e)
    {
        SetMusicText(false);
    }
    private void MusicManager_OnMusicUnmuteAction(object sender, EventArgs e)
    {
        SetMusicText(true);
    }
    private void SoundManager_OnSoundMuteAction(object sender, EventArgs e)
    {
        soundText.text = "SFX: OFF";
    }
    private void SoundManager_OnSoundUnmuteAction(object sender, EventArgs e)
    {
        soundText.text = "SFX: ON";
    }

    public void ShowTutorialPanel()
    {
        tutorialPanel.SetActive(true);
        panel1.SetActive(true);
        panel2.SetActive(false);
    }
    public void ShowPanel1()
    {
        panel1.SetActive(true);
        panel2.SetActive(false);
    }
    public void ShowPanel2()
    {
        panel1.SetActive(false);
        panel2.SetActive(true);
    }
    public void HideTutorialPanel()
    {
        tutorialPanel.SetActive(false);
    }
}
