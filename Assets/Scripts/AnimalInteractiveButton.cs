using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class AnimalInteractiveButton : InteractiveButton
{
    bool isRotated = false;
    Transform boneObject;

    override public void OnValueChanged(bool value)
    {
        if(!isDisabled)
        {
            isRotated = !isRotated;
            isDisabled = true;
            foreach (var bone in infoButtonData.bones)
            {
                boneObject = itemObject.GetComponentsInChildren<Transform>().Where((e) => e.name.Equals(bone.name)).First();
                Offset boneRotationOffset = new Offset(bone.rotationOffset);

                if (!isRotated)
                {
                    boneRotationOffset.x = bone.rotationOffset.x * -1;
                    boneRotationOffset.y = bone.rotationOffset.y * -1;
                    boneRotationOffset.z = bone.rotationOffset.z * -1;
                }

                //boneRotationOffset.x = IsOddChild(boneObject) ? bone.rotationOffset.x * -1 : bone.rotationOffset.x;

                StartCoroutine(RotateBone(boneObject, boneRotationOffset));
            }
        }
    }

    bool IsOddChild(Transform transform)
    {
        return IsParentArmature(transform) == -1;
    }

    int IsParentArmature(Transform transform) {
        Debug.Log(transform.gameObject.name);
        if (transform.gameObject.name.Equals("Armature"))
        {
            return 1;
        }

        return IsParentArmature(transform.parent) * -1;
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
}