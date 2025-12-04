
using System.Collections.Generic;
using UnityEngine;

public class InfoHubViewHandler : MonoBehaviour 
{
    public InfoHubView currentView;
    [SerializeField] RectTransform background;
    [SerializeField] InfoHubView defaultView;
    private InfoHub infoHub;
    
    private void Start()
    {
        infoHub = transform.GetComponentInParent<InfoHub>();
        if (defaultView != null)
        {
            SetView(defaultView, null);
        }
    }
    
    public void SetView(InfoHubView view, List<IHViewElement> paramElements)
    {
        currentView?.DestroyView();

        currentView = Instantiate(view, background);
        
        var transformCopy = Utilities.CopyTransform(currentView.transform);
        Utilities.ResetTransformFromCopy(currentView.transform, transformCopy);
        
        view.InitListeners(infoHub);
        var elements = view.GetElements();
        currentView.BuildView(paramElements ?? elements);
    }

    public void RebuildCurrentView()
    {
        if (currentView != null)
        {
            var elements = currentView.GetElements();
            currentView.ReBuildView(elements);
        }
    }
}