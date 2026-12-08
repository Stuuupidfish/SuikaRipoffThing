using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }
    [SerializeField] private AudioSource audioSource;
    public event EventHandler OnSoundMuteAction;
    public event EventHandler OnSoundUnmuteAction;
    [SerializeField] private List<AudioClip> mergeSounds;
    [SerializeField] private List<AudioClip> dropSounds;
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
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        GameInput.Instance.OnBallDropAction += GameInput_OnBallDropAction;
        MergeManager.Instance.OnBallCreateAction += MergeManager_OnBallCreateAction;

        LoadSoundSettings();
    }
    private void OnDestroy()
    {
        GameInput.Instance.OnBallDropAction -= GameInput_OnBallDropAction;
        MergeManager.Instance.OnBallCreateAction -= MergeManager_OnBallCreateAction;
        SaveSoundSettings();
    }
    private void SaveSoundSettings()
    {
        GameData gameData = GameData.Instance;
        if (gameData != null)
        {
            gameData.SoundsEnabled = audioSource.volume > 0;
        }
        else
        {
            Debug.LogError("GameData instance not found!");
        }
    }
    private void LoadSoundSettings()
    {
        GameData gameData = GameData.Instance;
        if (gameData != null)
        {
            if (!gameData.SoundsEnabled)
            {
                Mute();
                OnSoundMuteAction?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                Unmute();
                OnSoundUnmuteAction?.Invoke(this, EventArgs.Empty);
            }
        }
        else
        {
            Debug.LogError("GameData instance not found!");
        }
    }
    private void MergeManager_OnBallCreateAction(object sender, EventArgs e)
    {
        PlayMergeSound();
    }
    private void PlayMergeSound()
    {
        int randomIndex = UnityEngine.Random.Range(0, mergeSounds.Count);
        AudioClip randomMergeSound = mergeSounds[randomIndex];
        audioSource.PlayOneShot(randomMergeSound);
    }
    private void GameInput_OnBallDropAction(object sender, EventArgs e)
    {
        PlayDropSound();
    }
    private void PlayDropSound()
    {
        int randomIndex = UnityEngine.Random.Range(0, dropSounds.Count);
        AudioClip randomDropSound = dropSounds[randomIndex];
        audioSource.PlayOneShot(randomDropSound);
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
        OnSoundMuteAction?.Invoke(this, EventArgs.Empty);
    }
    private void Unmute()
    {
        audioSource.volume = 1;
        OnSoundUnmuteAction?.Invoke(this, EventArgs.Empty);
    }
}
