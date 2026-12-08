using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
public class MusicManager : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    public static MusicManager Instance { get; private set; }
    public event EventHandler OnMusicMuteAction;
    public event EventHandler OnMusicUnmuteAction;
    [SerializeField] private Button musicButton;
    private bool isFirstScene = true;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        LoadMusicSettings();
        if (!audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }
    public void LinkButton()
    {
        GameObject buttonObject = GameObject.Find("Music");
        musicButton = buttonObject.GetComponent<Button>();

        // The first scene's button is already wired in the Inspector.
        if (!isFirstScene)
        {
            musicButton.onClick.RemoveListener(ToggleMute);
            musicButton.onClick.AddListener(ToggleMute);
        }

        isFirstScene = false;
    }
    private void OnDestroy()
    {
        if (Instance != this) return;
        SaveMusicSettings();
        Instance = null;
    }
    private void SaveMusicSettings()
    {
        GameData gameData = GameData.Instance;
        if (gameData != null)
        {
            gameData.MusicEnabled = audioSource.volume > 0;
        }
        else
        {
            Debug.LogError("GameData instance not found!");
        }
    }
    private void LoadMusicSettings()
    {
        GameData gameData = GameData.Instance;
        if (gameData != null)
        {
            if (!gameData.MusicEnabled)
            {
                Mute();
            }
            else
            {
                Unmute();
            }
        }
        else
        {
            Debug.LogError("GameData instance not found!");
        }
    }
    public void ToggleMute()
    {
        if (audioSource.volume > 0)
        {
            Mute();
        }
        else
        {
            Unmute();
        }
    }
    private void Mute()
    {
        audioSource.volume = 0;
        SaveMusicSettings();
        OnMusicMuteAction?.Invoke(this, EventArgs.Empty);
    }
    private void Unmute()
    {
        audioSource.volume = 1;
        SaveMusicSettings();
        OnMusicUnmuteAction?.Invoke(this, EventArgs.Empty);
    }
}
