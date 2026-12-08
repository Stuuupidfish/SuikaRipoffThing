using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance { get; private set; }
    public static event EventHandler OnChanged;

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
    private int highScore;
    public int HighScore
    {
        get
        {
            return highScore;
        }
        set
        {
            if (highScore == value) return;
            highScore = value;
            OnChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    public bool SoundsEnabled { get; set; } = true;

    private bool musicEnabled = true;
    public bool MusicEnabled
    {
        get
        {
            return musicEnabled;
        }
        set
        {
            if (musicEnabled == value) return;
            musicEnabled = value;
            OnChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    public List<int> PointsList { get; set; } = new List<int>();
    public List<string> NameList { get; set; } = new List<string>();
    [Serializable]
    public class SaveData
    {
        public int HighScore;
        public bool SoundsEnabled;
        public bool MusicEnabled;
        public List<int> PointsList;
        public List<string> NameList;
    }
    public SaveData GetSaveData()
    {
        SaveData saveData = new SaveData();
        saveData.HighScore = HighScore;
        saveData.SoundsEnabled = SoundsEnabled;
        saveData.MusicEnabled = MusicEnabled;
        saveData.PointsList = PointsList;
        saveData.NameList = NameList;
        return saveData;
    }
    public void LoadSaveData(SaveData saveData)
    {
        HighScore = saveData.HighScore;
        SoundsEnabled = saveData.SoundsEnabled;
        MusicEnabled = saveData.MusicEnabled;
        PointsList = saveData.PointsList;
        NameList = saveData.NameList;
    }
}
