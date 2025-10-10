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
        if (Input.GetKey(KeyCode.UpArrow))
        {
            rb.position += new Vector3(0,0,0.1f);
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            rb.position += new Vector3(0,0,-0.1f);
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            rb.position += new Vector3(-0.1f,0,0);
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            rb.position += new Vector3(0.1f,0,0);
        }
    }
    public void Drop()
    {
        rb.isKinematic = false;
        currentSphere = createNextSphere();
        rb = currentSphere.GetComponent<Rigidbody>();
        rb.isKinematic = true;

    }
    public GameObject createNextSphere()
    {
        int randomIndex = Random.Range(0, indexLimit);
        return Instantiate(spheres[randomIndex], new Vector3(0, 13, 0), Quaternion.identity);
    }
}
