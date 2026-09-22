using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHTabButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI title;

    public Button Button => button;

    public void Initialize(string buttonName, Sprite buttonIcon, Action onClick)
    {
        gameObject.name = buttonName;
        title.text = buttonName;
        icon.sprite = buttonIcon;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onClick());
    }

    public void SetInteractable(bool interactable)
    {
        button.interactable = interactable;
    }
}