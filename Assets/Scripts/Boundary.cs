using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boundary : MonoBehaviour
{
    [SerializeField] GameObject cameraOffset;
    [SerializeField] GameObject xRRig;
    [SerializeField] GameObject mainCamera;
    [SerializeField] Vector2 size;
    [SerializeField] Vector2 middle;
    [SerializeField] GameObject Plane;
    Vector2 min;
    Vector2 max;

    void Awake()
    {
        transform.localPosition = new Vector3(middle.x, transform.localPosition.y, middle.y);
        transform.localScale = new Vector3(size.x, transform.localScale.y, size.y);
        min = middle - size * 0.5f;
        max = middle + size * 0.5f;

        if (Plane != null)
        {
            Plane.transform.localPosition = new Vector3(middle.x, Plane.transform.localPosition.y, middle.y);
            Plane.transform.localScale = new Vector3(size.x / 10f, Plane.transform.localScale.y, size.y / 10f);
        }
    }

    //private void OnTriggerExit(Collider other)
    //{
    //    if (other.gameObject.CompareTag("MainCamera"))
    //    {
    //        Vector3 camOffset1 = other.transform.localPosition + xRRig.transform.localPosition;
    //        Vector3 desiredCameraWorldPos;

    //        Vector2 min = middle - size * 0.5f;
    //        Vector2 max = middle + size * 0.5f;

    //        Vector3 clampedPosition = camOffset1;
    //        Debug.Log(clampedPosition);
    //        clampedPosition.x = Mathf.Clamp(clampedPosition.x, min.x, max.x);
    //        clampedPosition.z = Mathf.Clamp(clampedPosition.z, min.y, max.y);

    //        desiredCameraWorldPos = clampedPosition;
    //        Debug.Log(desiredCameraWorldPos);


    //        Vector3 camOffset2 = other.transform.position - xRRig.transform.position;
    //        xRRig.transform.position = desiredCameraWorldPos - camOffset2 + cameraOffset.transform.localPosition;
    //        xRRig.transform.rotation = Quaternion.identity;
    //    }
    //}

    void LateUpdate()
    {
        Vector3 cameraWorldPos = mainCamera.transform.position;

        float clampedX = Mathf.Clamp(cameraWorldPos.x, min.x, max.x);
        float clampedZ = Mathf.Clamp(cameraWorldPos.z, min.y, max.y);

        if (cameraWorldPos.x != clampedX || cameraWorldPos.z != clampedZ)
        {
            Vector3 cameraOffsetFromRig = mainCamera.transform.position - xRRig.transform.position;

            Vector3 desiredCameraPos = new Vector3(clampedX, cameraWorldPos.y, clampedZ);
            Vector3 newRigPos = desiredCameraPos - cameraOffsetFromRig;

            xRRig.transform.position = newRigPos;
        }
    }

    public Vector2 GetSize(){
        return size;
    }
    public Vector2 GetMiddle(){
        return middle;
    }
}
