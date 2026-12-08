using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxController : MonoBehaviour
{
    [SerializeField] private GameObject box;
    [SerializeField] private Transform boxCenter;
    [SerializeField] private Transform cameraTransform;
    private GameInput gameInput;
    private Vector3 initialBoxPosition;
    private Quaternion initialBoxRotation;
    private Vector3 initialCameraPosition;
    private Quaternion initialCameraRotation;
    private float cameraPitch;

    private void Start()
    {
        gameInput = GameInput.Instance;
        initialBoxPosition = box.transform.position;
        initialBoxRotation = box.transform.rotation;
        initialCameraPosition = cameraTransform.position;
        initialCameraRotation = cameraTransform.rotation;
    }

    private void Update()
    {
        if (GameManager.Instance.IsGameOver) return;
        Vector2 vector2 = gameInput.GetBoxMovementVectorNormalized();
        box.transform.RotateAround(Vector3.zero, Vector3.up, vector2.x * 50 * Time.deltaTime);

        float targetPitch = Mathf.Clamp(cameraPitch + vector2.y * 50 * Time.deltaTime, -85f, 85f);
        float pitchChange = targetPitch - cameraPitch;
        cameraTransform.RotateAround(boxCenter.position, cameraTransform.right, pitchChange);
        cameraPitch = targetPitch;
    }

    public void ResetCamera()
    {
        box.transform.position = initialBoxPosition;
        box.transform.rotation = initialBoxRotation;
        cameraTransform.position = initialCameraPosition;
        cameraTransform.rotation = initialCameraRotation;
        cameraPitch = 0f;
    }
}
