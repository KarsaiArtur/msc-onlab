using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public class AnimalFoodSocket : MonoBehaviour
{
    private UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor socket;
    [SerializeField] string foodName;
    public bool isCorrect = false;

    void Start()
    {
        socket = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor>();
    }

    void Update()
    {
        if (socket.interactablesSelected.Count != 0 && ((UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable)socket.interactablesSelected[0]).gameObject.GetComponent<AnimalFood>().foodName == foodName)
        {
            isCorrect = true;
        }
        else if (isCorrect)
        {
            isCorrect = false;
        }
    }
}
