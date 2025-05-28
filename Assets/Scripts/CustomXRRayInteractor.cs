using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class CustomXRRayInteractor : XRRayInteractor
{
    [SerializeField] List<string> notForceGrabTags = new();

    protected override void OnSelectEntered(XRBaseInteractable interactable)
    {
        if (!notForceGrabTags.Contains(interactable.tag))
        {
            attachTransform.position = transform.position;
        }

        base.OnSelectEntered(interactable);
    }
}
