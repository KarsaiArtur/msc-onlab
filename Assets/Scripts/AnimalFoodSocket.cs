using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class AnimalFoodSocket : MonoBehaviour
{
    private XRSocketInteractor socket;
    [SerializeField] string tag;
    public bool isCorrect = false;

    void Start()
    {
        socket = GetComponent<XRSocketInteractor>();
    }

    void Update()
    {
        if (socket.interactablesSelected.Count != 0 && ((XRBaseInteractable)socket.interactablesSelected[0]).CompareTag(tag))
        {
            isCorrect = true;
        }
        else if (isCorrect)
        {
            isCorrect = false;
        }
    }
}
