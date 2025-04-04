using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class InteractiveButton : MonoBehaviour
{
    Transform cam;
    Animal animal;
    InteractionButtonData infoButtonData;
    bool isDisabled = false;
    bool isRotated = false;
    Transform boneObject;

    void Start()
    {
        cam = GameObject.FindGameObjectWithTag("MainCamera").transform;
        GetComponent<Toggle>().onValueChanged.AddListener(OnValueChanged);
    }
    void LateUpdate()
    {
        Vector3 direction = transform.position + cam.forward;

        transform.LookAt(direction);
    }
    
    void OnValueChanged(bool value)
    {
        if(!isDisabled)
        {
            isRotated = !isRotated;
            isDisabled = true;
            foreach(var bone in infoButtonData.bones)
            {
                boneObject = animal.GetComponentsInChildren<Transform>().Where((e) => e.name.Equals(bone.name)).First();
                Offset boneRotationOffset = new Offset(bone.rotationOffset);

                if(!isRotated)
                {
                    boneRotationOffset.x = bone.rotationOffset.x * -1;
                    boneRotationOffset.y = bone.rotationOffset.y * -1;
                    boneRotationOffset.z = bone.rotationOffset.z * -1;
                }

                Debug.Log(boneObject.name);
                Debug.Log(boneObject.parent.name);
                Debug.Log(boneObject.parent.localRotation.eulerAngles);
                Debug.Log(boneObject.parent.rotation.eulerAngles);
                StartCoroutine(RotateBone(boneObject, boneRotationOffset));
            }
        }
    }


    IEnumerator RotateBone(Transform boneObject, Offset boneRotationOffset)
    {
        for(int i = 0; i<200; i++)
        {
            var rotation = new Vector3(
                boneObject.localRotation.eulerAngles.x + boneRotationOffset.x / 200,
                boneObject.localRotation.eulerAngles.y + boneRotationOffset.y / 200,
                boneObject.localRotation.eulerAngles.z + boneRotationOffset.z / 200
            );
            boneObject.localRotation = Quaternion.Euler(rotation);

            yield return new WaitForSeconds(0.0002f);
        }
        isDisabled = false;
    }

    public void SetData(InteractionButtonData infoButtonData, Animal animal){
        this.animal = animal;
        this.infoButtonData = infoButtonData;

    }
}