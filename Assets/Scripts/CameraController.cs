using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class CameraController : MonoBehaviour
{
    [SerializeField] private GameObject target;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        
        if (Input.GetKey(KeyCode.S))
        {
            transform.RotateAround(target.transform.position, Vector3.right, -50 * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.W))
        {
            transform.RotateAround(target.transform.position, Vector3.right, 50 * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.D))
        {
            transform.RotateAround(target.transform.position, Vector3.up, -50 * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.A))
        {
            transform.RotateAround(target.transform.position, Vector3.up, 50 * Time.deltaTime);
        }
        
        Vector3 direction = target.transform.position;
        transform.LookAt(direction);
    }
}
