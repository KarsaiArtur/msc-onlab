using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class IHListView : InfoHubView
{
    [SerializeField] string title;
    [SerializeField] IHListViewRow rowPrefab;
    [SerializeField] Transform listPanel;
    List<IHListViewRow> rowInstances;

    public override void BuildView(List<IHViewElement> elementList)
    {
        elementList ??= new List<IHViewElement>();
        rowInstances ??= new List<IHListViewRow>();

        foreach (var element in elementList)
        {
            var instance = Instantiate(rowPrefab, listPanel);
            Utilities.ResetTransform(instance.transform, rowPrefab.transform);
            instance.BuildRow(element);
            rowInstances.Add(instance);
        }
    }

    public override void ReBuildView(List<IHViewElement> elementList)
    {
        foreach (var row in rowInstances)
        {
            Destroy(row.gameObject);
        }
        rowInstances.Clear();
        BuildView(elementList);
    }

    public override void InitListeners(InfoHub infoHub)
    {
        rowPrefab.InitListeners(infoHub);
    }

    public override void DisposeListeners()
    {
        rowPrefab.DisposeListeners();
    }
    
    public override async Task<List<IHViewElement>> GetElements()
    {
        return await rowPrefab.GetElements();
    }
}
