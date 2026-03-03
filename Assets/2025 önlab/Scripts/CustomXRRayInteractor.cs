using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class CustomXRRayInteractor : UnityEngine.XR.Interaction.Toolkit.Interactors.XRRayInteractor
{
    [SerializeField] List<string> notForceGrabTags = new();
    [SerializeField] SelectTransformGizmo selectTransformGizmo;

    public Ray GetRay()
    {
        Transform origin = transform;
        return new Ray(origin.position, origin.forward);
    }

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        var interactable = args.interactableObject as UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable;
        if (interactable != null && !notForceGrabTags.Contains(interactable.tag))
        {
            attachTransform.position = transform.position;
        }

        if (interactable != null && interactable.CompareTag("InteractiveObject") && selectTransformGizmo != null)
        {
            selectTransformGizmo.DisableRuntimeTransformGameObj();
        }

        base.OnSelectEntered(args);
    }
}
