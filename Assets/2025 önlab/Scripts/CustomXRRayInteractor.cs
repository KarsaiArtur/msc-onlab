using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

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

    protected override void OnHoverEntered(HoverEnterEventArgs args)
    {
        var interactable = args.interactableObject as XRBaseInteractable;

        /*if (interactable != null && interactable.CompareTag("InteractiveObjectChild"))
        {
            Debug.Log("OKKKK");
        }*/

        base.OnHoverEntered(args);
    }
}
