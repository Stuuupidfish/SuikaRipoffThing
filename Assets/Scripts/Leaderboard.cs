using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class Leaderboard : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI[] Top7Names;
    [SerializeField] private TextMeshProUGUI[] Top7Points;
    //each entry has a text for name and a child object with text for points
    [SerializeField] private TMP_InputField InputField;
    private const int MaxEntries = 7;
    private const int maxNameLength = 8;
    private List<int> pointsList = new List<int>();
    private List<string> nameList = new List<string>();
    private bool entryAdded;
    public void Start()
    {
        entryAdded = false;
        LoadLeaderboard();
    }
    public void AddEntry()
    {
        if (entryAdded) return; // Prevent adding multiple entries
        entryAdded = true;
        string name = InputField.text;
        int points = GameManager.Instance.Score;
        if (name.Length > maxNameLength)
        {
            name = name.Substring(0, maxNameLength);
        }
        if (IsDuplicateEntry(name, points))
        {
            Debug.Log("Duplicate entry. Not adding to leaderboard.");
            return;
        }
        pointsList.Add(points);
        pointsList.Sort((a, b) => b.CompareTo(a));
        nameList.Insert(pointsList.IndexOf(points), name);
        if (pointsList.Count > MaxEntries)
        {
            pointsList.RemoveAt(pointsList.Count - 1);
            nameList.RemoveAt(nameList.Count - 1);
        }
        UpdateLeaderboardUI();
        SaveLeaderboard();
    }
    private bool IsDuplicateEntry(string name, int points)
    {
        for (int i = 0; i < pointsList.Count; i++)
        {
            if (pointsList[i] == points && nameList[i] == name)
            {
                return true;
            }
        }
        return false;
    }
    private void UpdateLeaderboardUI()
    {
        for (int i = 0; i < MaxEntries; i++)
        {
            if (i < pointsList.Count)
            {
                Top7Names[i].text = nameList[i];
                Top7Points[i].text = pointsList[i].ToString();
            }
            else
            {
                Top7Names[i].text = "";
                Top7Points[i].text = "";
            }
        }
    }
    private void LoadLeaderboard()
    {
        for (int i = 0; i < MaxEntries; i++)
        {
            if (i < GameData.Instance.PointsList.Count)
            {
                pointsList.Add(GameData.Instance.PointsList[i]);
                nameList.Add(GameData.Instance.NameList[i]);
            }
        }
        UpdateLeaderboardUI();
    }
    private void SaveLeaderboard()
    {
        GameData.Instance.PointsList = pointsList;
        GameData.Instance.NameList = nameList;
    }
}
