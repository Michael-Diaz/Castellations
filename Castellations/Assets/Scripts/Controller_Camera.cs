using System.Collections.Generic;
using UnityEngine;

public class Controller_Camera : MonoBehaviour
{
    [SerializeField] private List<Transform> cam_anchorPoints;
    private Transform cam_anchorTarget;

    [SerializeField] private float cam_anchorSpeed;

    [SerializeField] private bool test_runMethod;
    private int test_index;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam_anchorTarget = cam_anchorPoints[0];
    }

    // Update is called once per frame
    void Update()
    {
        if (test_runMethod)
        {
            TestMethod();
            test_runMethod = false;
        }

        Camera.main.transform.position = Vector3.Lerp(Camera.main.transform.position, cam_anchorTarget.position, cam_anchorSpeed);
        Camera.main.transform.rotation = Quaternion.Euler(Vector3.Lerp(Camera.main.transform.eulerAngles, cam_anchorTarget.eulerAngles, cam_anchorSpeed));
    }

    private void TestMethod()
    {
        test_index = (test_index + 1) % cam_anchorPoints.Count;
        SwapCameraTransform(test_index);
    }

    private void SwapCameraTransform(int new_anchorIndex)
    {
        cam_anchorTarget = cam_anchorPoints[new_anchorIndex];
    }
}
