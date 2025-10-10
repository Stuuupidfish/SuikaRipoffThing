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
        // basic checks
        if (s1 == null || s2 == null) return;
        if (s1.Points != s2.Points) return; // only merge equal-point spheres

        // prevent double-merge: if either is already merging, abort
        if (s1.IsMerging || s2.IsMerging) return;

        // mark as merging (first caller wins)
        s1.IsMerging = true;
        s2.IsMerging = true;

        // choose prefab: prefer s1.NextTier, fall back to s2.NextTier
        GameObject prefab = s1.NextTier ?? s2.NextTier;
        if (prefab == null)
        {
            Debug.LogWarning($"MergeManager: No NextTier prefab on either sphere ({s1.name},{s2.name}). Aborting merge.");
            s1.IsMerging = s2.IsMerging = false;
            return;
        }

        Debug.Log($"MergeManager: Merging {s1.name} + {s2.name} -> {prefab.name} at {contactPoint}");
        Instantiate(prefab, contactPoint, Quaternion.identity);

        // destroy source gameobjects
        if (s1 != null && s1.gameObject != null) Destroy(s1.gameObject);
        if (s2 != null && s2.gameObject != null && s2.gameObject != s1?.gameObject) Destroy(s2.gameObject);
    }
    public void createMergedSphere(Sphere sphere, Vector3 contactPoint)
    {
        GameObject newSphere = Instantiate(sphere.NextTier, contactPoint, Quaternion.identity);
    }
}
