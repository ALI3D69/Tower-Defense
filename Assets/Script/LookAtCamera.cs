using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    [SerializeField] Transform t;
    Transform cam;

    void Start()
    {
        cam = CameraManager.Instance.GetCam().transform;
    }

    void FixedUpdate()
    {
        t.LookAt(cam, Vector3.up);
    }
}
