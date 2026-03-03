using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class InfoHubGrabHandler : MonoBehaviour
{
    [SerializeField] GameObject UI;
    [SerializeField] InfoHub infoHub;
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;

    private void Awake()
    {
        grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectEntered.AddListener(infoHub.OnGrab);
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        if (args.interactorObject is UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor)
        {
            UI.SetActive(false);
        }
        else
        {
            UI.GetComponent<InfoHub>().OnGrab(args);
        }
    }
}
