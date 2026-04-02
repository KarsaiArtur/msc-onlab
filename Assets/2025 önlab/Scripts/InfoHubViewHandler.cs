
using System.Collections.Generic;
using UnityEngine;

public class InfoHubViewHandler : MonoBehaviour 
{
    public InfoHubView currentView;
    InfoHubView previousViewPrefab;
    InfoHubView currentViewPrefab;
    [SerializeField] RectTransform background;
    [SerializeField] InfoHubView defaultView;
    private InfoHub infoHub;
    private GameObject currentKeyboard;
    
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
        previousViewPrefab = currentViewPrefab;
        currentViewPrefab = view;

        currentView?.DestroyView();

        currentView = Instantiate(view, background);
        
        var transformCopy = Utilities.CopyTransform(currentView.transform);
        Utilities.ResetTransformFromCopy(currentView.transform, transformCopy);
        
        //view.InitListeners(infoHub);
        var elements = view.GetElements();
        currentView.BuildView(paramElements ?? elements);
        currentView.InitListeners(infoHub);
    }

    public void GoBackView()
    {
        if (previousViewPrefab != null)
        {
            SetView(previousViewPrefab, null);
        }
    }

    public void RebuildCurrentView()
    {
        if (currentView != null)
        {
            var elements = currentView.GetElements();
            currentView.ReBuildView(elements);
        }
    }

    public void SetCurrentKeyboard(GameObject keyboard)
    {
        if (currentKeyboard != null)
        {
            currentKeyboard.SetActive(false);
        }
        currentKeyboard = keyboard;

        currentKeyboard.SetActive(true);
    }
}