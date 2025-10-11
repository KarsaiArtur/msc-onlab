using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public abstract class InfoHubView : MonoBehaviour
{
    protected Button selectButton;
    [SerializeField] Sprite buttonIcon;

    public abstract void BuildView(Transform parent, List<IHViewElement> elements);
    public virtual void SetOnSelect(Button button, UnityAction onSelect)
    {
        selectButton = button;
        selectButton.transform.GetChild(0).GetComponent<Image>().sprite = buttonIcon;
        selectButton.onClick.AddListener(onSelect);
    }

    public abstract List<IHViewElement> GetElements();
}
