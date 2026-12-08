using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using System;
public class DataPersistenceManager : MonoBehaviour
{
    private static DataPersistenceManager instance;
    public static DataPersistenceManager Instance
    {
        get
        {
            return instance;
        }
    }
    private const string SaveFileName = "savedata.json";
    private string SavePath
    {
        get
        {
            return Path.Combine(Application.persistentDataPath, SaveFileName);
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("wtf there should only be one instance");
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        LoadGameData();

        if (!File.Exists(SavePath))
        {
            SaveGameData();
        }

        GameData.OnChanged += GameData_OnChanged;
    }
    private void OnDestroy()
    {
        GameData.OnChanged -= GameData_OnChanged;
    }
    private void OnApplicationQuit()
    {
        SaveGameData();
    }
    private void GameData_OnChanged(object sender, EventArgs e)
    {
        SaveGameData();
    }
    public void SaveGameData()
    {
        GameData.SaveData gameData = GameData.Instance.GetSaveData();
        string json = JsonUtility.ToJson(gameData, true);
        File.WriteAllText(SavePath, json);
    }
    public void LoadGameData()
    {
        if (!File.Exists(SavePath))
        {
            return;
        }

        string json = File.ReadAllText(SavePath);
        GameData.SaveData gameData = JsonUtility.FromJson<GameData.SaveData>(json);
        GameData.Instance.LoadSaveData(gameData);
    }
}
