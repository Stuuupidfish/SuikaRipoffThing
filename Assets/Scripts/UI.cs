using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class UI : MonoBehaviour
{
    // Start is called before the first frame update
    public TextMeshProUGUI scoreText;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject gameOver;
    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        scoreText.text = "Score: 0";
        gameOver.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        scoreText.text = "Score: " + gameManager.Score;
    }
    public void GameOver()
    {
        gameOver.SetActive(true);
    }
}
