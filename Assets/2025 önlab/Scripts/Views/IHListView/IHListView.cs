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
    [SerializeField] ScrollRect scrollRect;
    List<IHListViewRow> rowInstances;
    private IHListViewRow listenerRow;

    public override void BuildView(List<IHViewElement> elementList)
    {
        elementList ??= new List<IHViewElement>();
        rowInstances ??= new List<IHListViewRow>();
        foreach (var row in rowInstances)
        {
            row.DestroyRow();
        }
        rowInstances.Clear();

        foreach (var element in elementList)
        {
            BuildRow(element);
        }

        if (listenerRow == null)
        {
            var instance = Instantiate(rowPrefab, listPanel);
            Utilities.ResetTransform(instance.transform, rowPrefab.transform);
            listenerRow = instance;
            instance.gameObject.SetActive(false);
            listenerRow.BuildFinished(this);
        }

        listenerRow.RowsLoaded(elementList);
    }

    public void BuildRow(IHViewElement element)
    {
        var instance = Instantiate(rowPrefab, listPanel);
        Utilities.ResetTransform(instance.transform, rowPrefab.transform);
        instance.BuildRow(element);
        rowInstances.Add(instance);
        instance.InitListeners();
        
    }

    public override void ReBuildView(List<IHViewElement> elementList)
    {
        BuildView(elementList);
    }

    public override void InitListeners(InfoHub infoHub)
    {
        listenerRow.InitListenerRowListeners(this);
    }

    public override void DisposeListeners()
    {
        listenerRow?.DisposeListenerRowListeners();
        if (rowInstances == null)
            return;

        foreach (var row in rowInstances)
        {
            row.DisposeListeners();
        }
    }
    
    public override async Task<List<IHViewElement>> GetElements()
    {
        return await rowPrefab.GetElements();
    }

    public void ScrollToElement(int index)
    {
        var indexFloat = (float)index;
        var allCount = (float)rowInstances.Count - 1;

        float normalizedPosition = 1 - (indexFloat / allCount);

        scrollRect.verticalNormalizedPosition = normalizedPosition;
    }
}
