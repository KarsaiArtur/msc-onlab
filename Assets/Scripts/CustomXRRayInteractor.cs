using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class CustomXRRayInteractor : XRRayInteractor
{
    protected override void OnSelectEntered(XRBaseInteractable interactable)
    {
        if (!interactable.CompareTag("Animal"))
        {
            attachTransform.position = transform.position;
        }

        base.OnSelectEntered(interactable);
    }
}
