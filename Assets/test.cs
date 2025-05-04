using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.AffordanceSystem.Receiver.Primitives;

public class test : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        var f = GetComponentsInChildren<Transform>();
        foreach (var a in f)
        {
            //Debug.Log(a);
            //a.localRotation = Quaternion.Euler(a.eulerAngles.x + 30, a.eulerAngles.y + 30, a.eulerAngles.z + 30);
            StartCoroutine(RotateBone(a.transform, new Vector3(60, 60, 60)));
        }
    }

    IEnumerator RotateBone(Transform boneObject, Vector3 boneRotationOffset)
    {
        for (int i = 0; i < 1000; i++)
        {
            var rotation = new Vector3(
                boneObject.localRotation.eulerAngles.x + boneRotationOffset.x / 1000,
                boneObject.localRotation.eulerAngles.y + boneRotationOffset.y / 1000,
                boneObject.localRotation.eulerAngles.z + boneRotationOffset.z / 1000
            );
            boneObject.localRotation = Quaternion.Euler(rotation);

            yield return new WaitForSeconds(0.001f);
        }
    }
}