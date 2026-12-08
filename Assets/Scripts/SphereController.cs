using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public class SphereController : MonoBehaviour
{
    public static SphereController Instance { get; private set; }
    [SerializeField] private GameObject[] spheres;
    private GameObject currentSphere;
    public int NextBall { get; private set; }
    public event EventHandler OnNextBallSetAction;
    int indexLimit = 2;
    int highestProgression = 5;
    int highestPointsEarned = 2;
    bool isDropping = false;
    [SerializeField] private GameObject container;
    [SerializeField] private Vector3 relativeSpawnPoint;
    private GameInput gameInput;

    [SerializeField] private Transform leftWall;
    [SerializeField] private Transform rightWall;
    [SerializeField] private Transform backWall;
    [SerializeField] private Transform frontWall;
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
    void Start()
    {
        NextBall = UnityEngine.Random.Range(0, indexLimit);
        currentSphere = CreateNextSphere();
        currentSphere.GetComponent<Rigidbody>().isKinematic = true;
        isDropping = false;

        gameInput = GameInput.Instance;
        gameInput.OnBallDropAction += GameInput_OnBallDropAction;
    }
    private void OnDestroy()
    {
        gameInput.OnBallDropAction -= GameInput_OnBallDropAction;
    }
    private void GameInput_OnBallDropAction(object sender, System.EventArgs e)
    {
        Drop();
    }
    private void Update()
    {
        if (currentSphere == null)
        {
            return;
        }
        Vector2 vector2 = gameInput.GetBallMovementVectorNormalized();
        Vector3 newWorldPosition = currentSphere.transform.position + new Vector3(vector2.x, 0, vector2.y) * 10 * Time.deltaTime;
        Transform border = leftWall.parent;
        Vector3 newLocalPosition = border.InverseTransformPoint(newWorldPosition);
        float leftLimit = border.InverseTransformPoint(leftWall.position).x;
        float rightLimit = border.InverseTransformPoint(rightWall.position).x;
        float frontLimit = border.InverseTransformPoint(frontWall.position).z;
        float backLimit = border.InverseTransformPoint(backWall.position).z;

        newLocalPosition.x = Mathf.Clamp(newLocalPosition.x, leftLimit, rightLimit);
        newLocalPosition.z = Mathf.Clamp(newLocalPosition.z, frontLimit, backLimit);
        currentSphere.transform.position = border.TransformPoint(newLocalPosition);
    }
    public void Drop()
    {
        if (isDropping || GameManager.Instance.IsGameOver) return; // ignore spam
        if (currentSphere != null)
        {
            Rigidbody currentRigidbody = currentSphere.GetComponent<Rigidbody>();
            if (currentRigidbody != null)
            {
                currentRigidbody.isKinematic = false;
            }
        }
        currentSphere = null;
        isDropping = true;
        StartCoroutine(SpacedGeneration());
    }
    IEnumerator SpacedGeneration()
    {
        yield return new WaitForSeconds(1);
        currentSphere = CreateNextSphere();
        currentSphere.GetComponent<Rigidbody>().isKinematic = true;
        isDropping = false;
    }
    public GameObject CreateNextSphere()
    {
        GameObject newSphere = Instantiate(spheres[NextBall], container.transform.position, Quaternion.identity, container.transform);
        newSphere.transform.SetParent(container.transform);
        newSphere.transform.localPosition = relativeSpawnPoint;
        NextBall = UnityEngine.Random.Range(0, indexLimit);
        OnNextBallSetAction?.Invoke(this, EventArgs.Empty);
        return newSphere;
    }
    public void UpdateAvailableSpheres(Sphere sphere)
    {
        if (highestPointsEarned < highestProgression && sphere.Points > highestPointsEarned)
        {
            highestPointsEarned = sphere.Points;
            indexLimit++;
        }
    }
}
