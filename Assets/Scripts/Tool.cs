using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Tool : MonoBehaviour
{
    private XRGrabInteractable grabInteractable;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        grabInteractable.selectEntered.AddListener(OnGrab);
    }

    private void OnDestroy()
    {
        grabInteractable.selectEntered.RemoveListener(OnGrab);
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        if (args.interactorObject is XRDirectInteractor)
        {
            grabInteractable.selectMode = InteractableSelectMode.Multiple;
            grabInteractable.focusMode = InteractableFocusMode.Multiple;
        }
        else if (args.interactorObject is XRSocketInteractor)
        {
            grabInteractable.selectMode = InteractableSelectMode.Single;
            grabInteractable.focusMode = InteractableFocusMode.Single;
        }
    }
}
