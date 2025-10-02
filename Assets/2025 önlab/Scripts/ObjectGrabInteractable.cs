using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;
using UnityEngine.XR;
using System;

public class ObjectGrabInteractable : XRGrabInteractable
{
    float yRotation = 0;
    public InputActionProperty leftThumbstickAction;
    public InputActionProperty rightThumbstickAction;
    Rigidbody rb;
    [SerializeField] float rotationSpeed = 1f;
    bool isLocked = false;
    bool useGravity = false;
    bool phaseThrough = false;
    bool holdableByPlayer = false;

    private void Start()
    {
        leftThumbstickAction.action.Enable();
        rightThumbstickAction.action.Enable();
        rb = GetComponent<Rigidbody>();
        Reset();
    }

    private void LateUpdate()
    {
        if (isSelected && !isLocked)
        {
            Rotate();
        }
    }

    private void Rotate()
    {
        Vector2 thumbstickValue = new(0, 0);

        if (interactorsSelecting.Count == 1)
        {
            if (interactorsSelecting[0].transform.CompareTag("LeftController"))
            {
                thumbstickValue = leftThumbstickAction.action.ReadValue<Vector2>();
            }
            else if (interactorsSelecting[0].transform.CompareTag("RightController"))
            {
                thumbstickValue = rightThumbstickAction.action.ReadValue<Vector2>();
            }

            if (IsRotating(thumbstickValue))
            {
                yRotation = transform.rotation.eulerAngles.y - rotationSpeed * thumbstickValue.x;
            }
        }

        transform.rotation = Quaternion.Euler(0, yRotation, 0);
    }

    private bool IsRotating(Vector2 thumbstickValue)
    {
        float angle = Mathf.Atan2(thumbstickValue.y, thumbstickValue.x) * Mathf.Rad2Deg;
        return Math.Round(angle / 90) % 2 == 0 && (thumbstickValue.x != 0 || thumbstickValue.y != 0);
    }

    private void Reset()
    {
        if (!useGravity)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.constraints = RigidbodyConstraints.FreezeAll;
            transform.rotation = Quaternion.Euler(0, yRotation, 0);
        }
        else
        {
            rb.constraints = RigidbodyConstraints.None;
        }

        movementType = phaseThrough ? MovementType.Kinematic : MovementType.VelocityTracking;

        rb.useGravity = useGravity;
        rb.isKinematic = !useGravity;
    }

    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);

        if (!args.isCanceled && rb != null)
        {
            Reset();
        }
    }

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);

        if (rb != null && !isLocked)
        {
            rb.isKinematic = false;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            yRotation = transform.rotation.eulerAngles.y;
        }
    }
}
