using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Samples.SpatialKeyboard;

public class CustomInput : MonoBehaviour
{   
    [SerializeField] TMPro.TMP_InputField textInput;
    [SerializeField] XRKeyboardDisplay keyboard;

    private void Start()
    {
        var infoHub = transform.GetComponentInParent<InfoHub>();
        
        textInput.onSelect.AddListener((value) => 
        {
            infoHub.SetCurrentKeyboard(keyboard.gameObject);
        });

        keyboard.onTextSubmitted.AddListener((value) => 
        {
            keyboard.gameObject.SetActive(false);
        });
    }
}
