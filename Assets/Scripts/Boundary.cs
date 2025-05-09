using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boundary : MonoBehaviour
{
    [SerializeField] GameObject mainCamera;
    [SerializeField] GameObject cameraOffset;
    [SerializeField] GameObject xRRig;

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("MainCamera"))
        {
            Vector3 desiredCameraWorldPos = Vector3.zero;
            Vector3 camOffset = mainCamera.transform.position - xRRig.transform.position;
            xRRig.transform.position = desiredCameraWorldPos - camOffset + cameraOffset.transform.localPosition;
            xRRig.transform.rotation = Quaternion.identity;
        }
    }
}
