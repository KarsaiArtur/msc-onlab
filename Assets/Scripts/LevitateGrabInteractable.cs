using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;
using UnityEngine.XR;

public class LevitateGrabInteractable : XRGrabInteractable
{
    float yRotation = 0;

    private void LateUpdate()
    {
        if (isSelected)
        {
            float angle = 0;
            var device = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            if(device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primary2DAxis, out Vector2 joystickValue))
            {
                angle = Mathf.Atan2(joystickValue.y, joystickValue.x) * Mathf.Rad2Deg;
                GameObject.FindGameObjectWithTag("Test").transform.GetComponent<TextMeshProUGUI>().text = transform.position.ToString();

            }
            //var a = interactorsSelecting[0].transform.GetComponent<ActionBasedController>();
            //Vector2 joystick = a.translateAnchorAction.action.ReadValue<Vector2>();
            //Debug.Log(angle);
            //GameObject.FindGameObjectWithTag("Test").transform.GetComponent<TextMeshProUGUI>().text = angle.ToString();

            Rigidbody rb = GetComponent<Rigidbody>();
            //if(!IsRotating(angle))
            //    rb.constraints = RigidbodyConstraints.FreezeRotation;

            if (interactorsSelecting.Count == 1 && IsRotating(angle, joystickValue))
            {
                rb.constraints = RigidbodyConstraints.FreezePosition;
                transform.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y, 0);
            }
            else
            {
                rb.constraints = RigidbodyConstraints.FreezeRotation;
                transform.rotation = Quaternion.Euler(0, yRotation, 0);
            }
        }
    }

    private bool IsRotating(float angle, Vector2 joystickValue)
    {
        return (Mathf.Round(angle / 90) % 2 == 0 && (joystickValue.x != 0 || joystickValue.y != 0));
    }

    protected override void OnSelectExited(XRBaseInteractor interactor)
    {
        base.OnSelectExited(interactor);

        Rigidbody rb = GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.constraints = RigidbodyConstraints.FreezeAll;
            transform.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y, 0);
            //if (interactorsSelecting.Count > 0)
            //    transform.rotation = Quaternion.Euler(0, yRotation, 0);
            //else
                transform.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y, 0);
        }
    }

    protected override void OnSelectEntered(XRBaseInteractor interactor)
    {
        base.OnSelectEntered(interactor);

        Rigidbody rb = GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            //if (interactorsSelecting.Count > 1)
                yRotation = transform.rotation.y;
        }
    }
}
