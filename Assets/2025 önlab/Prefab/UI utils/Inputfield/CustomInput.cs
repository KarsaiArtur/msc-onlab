using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit.Samples.SpatialKeyboard;

public class CustomInput : MonoBehaviour
{
    [SerializeField] TMP_InputField textInput;
    [SerializeField] XRKeyboardDisplay keyboard;

    InfoHub infoHub;

    public string text
    {
        get
        {
            return textInput.text;
        }
    }

    public TMP_InputField.OnChangeEvent onValueChanged
    {
        get
        {
            return textInput.onValueChanged;
        }
    }

    void Start()
    {
        infoHub = transform.GetComponentInParent<InfoHub>();

        textInput.onSelect.AddListener(OnInputSelected);
        keyboard.onTextSubmitted.AddListener(OnTextSubmitted);
    }

    private void OnInputSelected(string value)
    {
        infoHub.SetCurrentKeyboard(keyboard.gameObject);
    }

    private void OnTextSubmitted(string value)
    {
        keyboard.gameObject.SetActive(false);
    }

    public void SetTextWithoutNotify(string value)
    {
        textInput.SetTextWithoutNotify(value);
    }

    public void Clear()
    {
        textInput.SetTextWithoutNotify("");
        textInput.DeactivateInputField();
        keyboard.gameObject.SetActive(false);
    }

    void OnDestroy()
    {
        textInput.onSelect.RemoveListener(OnInputSelected);
        keyboard.onTextSubmitted.RemoveListener(OnTextSubmitted);
    }
}