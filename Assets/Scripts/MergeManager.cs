using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MergeManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void RequestMerge(Sphere s1, Sphere s2, Vector3 contactPoint)
    {
        if (s1.NextTier != null && s2.NextTier != null)
        {
            s1.gameObject.SetActive(false);
            s2.gameObject.SetActive(false);
            createMergedSphere(s1, contactPoint);
            Destroy(s1.gameObject);
            Destroy(s2.gameObject);
        }
    }
    public void createMergedSphere(Sphere sphere, Vector3 contactPoint)
    {
        GameObject newSphere = Instantiate(sphere.NextTier, contactPoint, Quaternion.identity);
    }
}
