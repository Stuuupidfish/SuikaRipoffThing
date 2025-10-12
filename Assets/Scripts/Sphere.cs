using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sphere : MonoBehaviour
{
    [SerializeField] private int points;
    public int Points
    {
        get { return points; }
    }
    [SerializeField] private GameObject nextTier;
    public GameObject NextTier
    {
        get { return nextTier; }
    }
    private MergeManager mergeManager;
    private UI uI;
    void Start()
    {
        mergeManager = FindObjectOfType<MergeManager>();
        uI = FindObjectOfType<UI>();
    }
    void Update()
    {
        if (gameObject.transform.position.y < -6)
        {
            uI.GameOver();
        }
    }
    void OnCollisionEnter(Collision c)
    {
        if (c.gameObject.CompareTag("Sphere"))
        {
            var otherSphere = c.gameObject.GetComponent<Sphere>();
            if (otherSphere.nextTier != null && this.points == otherSphere.points)
            {
                ContactPoint contact = c.contacts[0];
                Vector3 point = contact.point;
                mergeManager.RequestMerge(this, otherSphere, point);
            }
        }
    }
}
