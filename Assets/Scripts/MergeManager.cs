using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public class MergeManager : MonoBehaviour
{
    private bool request1 = false;
    private bool request2 = false;
    private SphereController sphereController;
    private GameManager gameManager;
    [SerializeField] private GameObject box;
    public event EventHandler OnBallCreateAction;
    public static MergeManager Instance { get; private set; }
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
    // Start is called before the first frame update
    void Start()
    {
        sphereController = FindObjectOfType<SphereController>();
        gameManager = FindObjectOfType<GameManager>();
    }
    public void RequestMerge(Sphere s1, Sphere s2, Vector3 contactPoint)
    {
        if (request1 == false)
        {
            request1 = true;
        }
        else if (request1 == true && request2 == false)
        {
            request2 = true;
        }
        
        if (request1 && request2 == true)
        {
            request1 = false;
            request2 = false;
            if (s1.NextTier != null && s2.NextTier != null)
            {
                s1.gameObject.SetActive(false);
                s2.gameObject.SetActive(false);
                CreateMergedSphere(s1, contactPoint);
                sphereController.UpdateAvailableSpheres(s1);
                gameManager.UpdateScore(s1);
                Destroy(s1.gameObject);
                Destroy(s2.gameObject);
            }
        }
    }
    public void CreateMergedSphere(Sphere sphere, Vector3 contactPoint)
    {
        OnBallCreateAction?.Invoke(this, EventArgs.Empty);
        GameObject newSphere = Instantiate(sphere.NextTier, contactPoint, Quaternion.identity);
        newSphere.transform.SetParent(box.transform);
    }
}
