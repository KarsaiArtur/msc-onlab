using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public abstract class InfoHubView : MonoBehaviour
{
    [SerializeField] public Sprite buttonIcon;
    [SerializeField] public string buttonName;

    public abstract void BuildView(List<IHViewElement> elements);
    public abstract void ReBuildView(List<IHViewElement> elements);
    public virtual void InitListeners(InfoHub infoHub) {}
    public virtual void DisposeListeners() {}
    public virtual void SetOnSelect(Button button, UnityAction onSelect)
    {
        button.transform.GetChild(0).GetComponent<Image>().sprite = buttonIcon;
        button.onClick.AddListener(onSelect);
    }

    protected List<IHViewElement> elements = new();
    
    public virtual async Task<List<IHViewElement>> GetElements()
    {
        return elements;
    }

    public Sprite GetIcon()
    {
        return buttonIcon;
    }

    public string GetTitle()
    {
        return buttonName;
    }

    public virtual void SetElements(List<IHViewElement> elements)
    {
        this.elements = elements;
    }

    public virtual void DestroyView()
    {
        DisposeListeners();
        Destroy(gameObject);
    }
}
