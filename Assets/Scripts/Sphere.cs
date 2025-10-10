using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sphere : MonoBehaviour
{
    [SerializeField] private int points;
    // Public read-only access to points
    public int Points => points;
    // Merging guard to avoid double-merge races
    [HideInInspector] public bool IsMerging = false;
    [SerializeField] private GameObject nextTier;
    public GameObject NextTier
    {
        get { return nextTier; }
    }
    private MergeManager mergeManager;
    void Start()
    {
        mergeManager = FindObjectOfType<MergeManager>();
    }
    void Update()
    {
        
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
