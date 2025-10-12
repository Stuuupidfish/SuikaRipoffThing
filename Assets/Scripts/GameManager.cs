using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private int score;
    [SerializeField] private GameObject cam;
    public int Score
    {
        get { return score; }
        set { score = value; }
    }
    void Start()
    {
        score = 0;
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void UpdateScore(Sphere sphere)
    {
        score += sphere.Points;
    }
    public void Restart()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }
    public void ResetCamera()
    {
        cam.transform.position = new Vector3(0, 5, -20);
    }
}
