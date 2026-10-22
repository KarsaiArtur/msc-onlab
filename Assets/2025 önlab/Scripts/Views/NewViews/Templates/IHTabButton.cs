using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHTabButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI title;
    [SerializeField] private Color defaultColor;
    [SerializeField] private Color selectedColor;

    public Button Button => button;

    public virtual void Initialize(string buttonName, Sprite buttonIcon, Action onClick)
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

    public void ToggleButton(bool isSelected)
    {
        button.interactable = !isSelected;
        GetComponent<Image>().color = isSelected ? selectedColor : defaultColor;
    }
}