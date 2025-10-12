using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SphereController : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private GameObject[] spheres = new GameObject[7];
    [SerializeField] private GameObject currentSphere;
    private Rigidbody rb;
    int indexLimit = 2;
    int highestPointsEarned = 2;
    bool isDropping = false;
    void Start()
    {
        currentSphere = Instantiate(spheres[0], new Vector3(0, 13, 0), Quaternion.identity);;
        rb = currentSphere.GetComponent<Rigidbody>();
        rb.isKinematic = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Drop();
        }
        if (currentSphere != null && currentSphere.transform.position.z <= 1.1 && Input.GetKey(KeyCode.UpArrow))
        {
            rb.position += new Vector3(0, 0, 0.05f);
        }
        if (currentSphere != null && currentSphere.transform.position.z >= -2 && Input.GetKey(KeyCode.DownArrow))
        {
            rb.position += new Vector3(0, 0, -0.05f);
        }
        if (currentSphere != null && currentSphere.transform.position.x >= -3.5 && Input.GetKey(KeyCode.LeftArrow))
        {
            rb.position += new Vector3(-0.05f, 0, 0);
        }
        if (currentSphere != null && currentSphere.transform.position.x <= 3.5 && Input.GetKey(KeyCode.RightArrow))
        {
            rb.position += new Vector3(0.05f, 0, 0);
        }
    }
    public void Drop()
    {
        if (isDropping) return; // ignore spam
        rb.isKinematic = false;
        currentSphere = null;
        isDropping = true;
        StartCoroutine(SpacedGeneration());

    }
    IEnumerator SpacedGeneration()
    {
        yield return new WaitForSeconds(1);
        currentSphere = CreateNextSphere();
        rb = currentSphere.GetComponent<Rigidbody>();
        rb.isKinematic = true;
        isDropping = false;
    }
    public GameObject CreateNextSphere()
    {
        int randomIndex = Random.Range(0, indexLimit);
        return Instantiate(spheres[randomIndex], new Vector3(0, 13, 0), Quaternion.identity);
    }
    public void UpdateAvailableSpheres(Sphere sphere)
    {
        if (highestPointsEarned < 4 && sphere.Points > highestPointsEarned)
        {
            highestPointsEarned = sphere.Points;
            indexLimit++;
        }
    }
}
