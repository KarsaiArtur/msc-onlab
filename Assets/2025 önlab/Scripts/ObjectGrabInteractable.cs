using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using System;
using System.Linq;

public class ObjectGrabInteractable : UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable
{
    public TutorialPresenter TutorialPresenter
    {
        get
        {
            return AppInit.Instance.TutorialPresenter;
        }
    }

    public float yRotation = 0;
    public InputActionProperty leftThumbstickAction;
    public InputActionProperty rightThumbstickAction;
    Rigidbody _rigidbody;
    public MeshCollider _meshCollider;
    [SerializeField] float rotationSpeed = 1f;
    [SerializeField] InteractiveObject tutorialObject;
    public bool isLocked = false;
    public bool useGravity = false;
    public bool phaseThrough = true;
    public CoopTaskPlayerType holdableByPlayer = CoopTaskPlayerType.NONE;
    public bool isConvex = false;

    private void Start()
    {
        leftThumbstickAction.action.Enable();
        rightThumbstickAction.action.Enable();

        colliders.Clear();
        foreach (var col in GetComponentsInChildren<Collider>())
        {
            colliders.Add(col);
        }
        _rigidbody = GetComponent<Rigidbody>();
        ResetObject();
    }

    public void ReAddColliders()
    {
        colliders.Clear();
        var childColliders = GetComponentsInChildren<Collider>().ToList();
        foreach (var col in childColliders)
        {
            colliders.Add(col);
        }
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
                if (_rigidbody.interpolation != RigidbodyInterpolation.None)
                {
                    _rigidbody.interpolation = RigidbodyInterpolation.None;
                }
            }
            else if (_rigidbody.interpolation != RigidbodyInterpolation.Interpolate && !phaseThrough)
            {
                _rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
            }
        }

        if (TutorialPresenter.GetTutorialMode() == TutorialMode.Editor)
        {
            transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x, yRotation, transform.rotation.eulerAngles.z);
        }
    }

    private bool IsRotating(Vector2 thumbstickValue)
    {
        float angle = Mathf.Atan2(thumbstickValue.y, thumbstickValue.x) * Mathf.Rad2Deg;
        return Math.Round(angle / 90) % 2 == 0 && (thumbstickValue.x != 0 || thumbstickValue.y != 0);
    }

    public void ResetObject()
    {
        if (_rigidbody == null)
            return;

        if (!useGravity || TutorialPresenter.GetTutorialMode() == TutorialMode.Editor)
        {
            _rigidbody.isKinematic = true;
            _rigidbody.linearVelocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
            _rigidbody.constraints = RigidbodyConstraints.FreezeAll;
            if (TutorialPresenter.GetTutorialMode() != TutorialMode.Play)
                transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x, yRotation, transform.rotation.eulerAngles.z);
        }
        else if (useGravity && !isLocked && TutorialPresenter.GetTutorialMode() == TutorialMode.Play)
        {
            _rigidbody.isKinematic = !useGravity;
            _rigidbody.constraints = RigidbodyConstraints.None;
        }

        if (TutorialPresenter.GetTutorialMode() == TutorialMode.Play && !isLocked)
        {
            if (holdableByPlayer == CoopTaskPlayerType.PLAYER_ONE)
                interactionLayers = InteractionLayerMask.GetMask("HoldableByPlayerOne");
            else if (holdableByPlayer == CoopTaskPlayerType.PLAYER_TWO)
                interactionLayers = InteractionLayerMask.GetMask("HoldableByPlayerTwo");
            else if (holdableByPlayer == CoopTaskPlayerType.BOTH)
                interactionLayers = InteractionLayerMask.GetMask("InteractiveObject");
            else
                interactionLayers = InteractionLayerMask.GetMask("Nothing");
        }

        _rigidbody.useGravity = useGravity;
        movementType = phaseThrough ? MovementType.Kinematic : MovementType.VelocityTracking;
        _rigidbody.interpolation = phaseThrough ? RigidbodyInterpolation.None : RigidbodyInterpolation.Interpolate;

        if (_meshCollider != null)
        {
            _meshCollider.convex = isConvex;
        }
    }

    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);

        if (!args.isCanceled && _rigidbody != null)
        {
            tutorialObject.OnRelease();
            ResetObject();
        }
    }

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);

        if (_rigidbody != null)
        {
            if (_meshCollider != null)
            {
                _meshCollider.convex = true;
            }

            if (!isLocked)
            {
                _rigidbody.isKinematic = false;
                if (TutorialPresenter.GetTutorialMode() == TutorialMode.Editor)
                {
                    _rigidbody.constraints = RigidbodyConstraints.FreezeRotation;
                }
                else
                {
                    _rigidbody.constraints = RigidbodyConstraints.None;
                }
            }
            yRotation = transform.rotation.eulerAngles.y;

            if (TutorialPresenter.GetTutorialMode() != TutorialMode.Play)
            {
                tutorialObject.OnGrab();
                GameObject.FindGameObjectWithTag("SelectTransformGizmo").GetComponent<SelectTransformGizmo>().DisableRuntimeTransformGameObj();
            }
        }
    }
}
