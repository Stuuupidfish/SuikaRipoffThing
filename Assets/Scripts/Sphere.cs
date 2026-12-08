using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sphere : MonoBehaviour
{
    [SerializeField] private int points;
    [SerializeField] private int id;
    public int Id
    {
        get { return id; }
        private set { id = value; }
    }
    public int Points
    {
        get { return points; }
    }
    [SerializeField] private GameObject nextTier;
    public GameObject NextTier
    {
        get { return nextTier; }
    }
    private UI uI;
    void Start()
    {
        uI = FindObjectOfType<UI>();
    }
    void Update()
    {
        if (gameObject.transform.position.y < -6)
        {
            GameManager.Instance.GameOver();
        }
    }
    private void OnCollisionEnter(Collision c)
    {
        if (c.gameObject.CompareTag("Sphere"))
        {
            Sphere otherSphere = c.gameObject.GetComponent<Sphere>();
            if (otherSphere.nextTier != null && Id == otherSphere.Id)
            {
                ContactPoint contact = c.contacts[0];
                Vector3 point = contact.point;
                MergeManager.Instance.RequestMerge(this, otherSphere, point);
            }
        }
    }
}
