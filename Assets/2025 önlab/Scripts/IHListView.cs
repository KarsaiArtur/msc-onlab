using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class IHListView : InfoHubView
{
    [SerializeField] string title;
    [SerializeField] IHListViewRow rowPrefab;
    [SerializeField] Transform listPanel;

    public override void BuildView(Transform parent, List<IHViewElement> elementList, InfoHubViewData data)
    {
        elementList ??= new List<IHViewElement>();
        var transformCopy = Utilities.CopyTransform(transform);
        transform.SetParent(parent);
        Utilities.ResetTransformFromCopy(transform, transformCopy);
        
        foreach (var element in elementList)
        {
            var instance = Instantiate(rowPrefab);
            instance.transform.SetParent(listPanel);
            Utilities.ResetTransform(instance.transform, rowPrefab.transform);
            instance.BuildRow(element);
        }
    }

    public override void SetOnSelect(Button button, UnityAction onSelect)
    {
        base.SetOnSelect(button, onSelect);
        selectButton.onClick.AddListener(onSelect);
    }
}

public class IHListViewData : InfoHubViewData
{
}
