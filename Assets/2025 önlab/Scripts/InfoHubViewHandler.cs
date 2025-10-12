
using UnityEngine;

public class InfoHubViewHandler : MonoBehaviour 
{
    public InfoHubView currentView;
    [SerializeField] RectTransform background;
    
    private void Start()
    {
        currentView = background.GetChild(0).GetComponent<InfoHubView>();
    }
    
    public void SetView(InfoHubView view)
    {
        currentView?.DestroyView();

        currentView = Instantiate(view, background);
        
        var transformCopy = Utilities.CopyTransform(currentView.transform);
        Utilities.ResetTransformFromCopy(currentView.transform, transformCopy);
        
        var elements = view.GetElements();
        currentView.BuildView(elements);
    }
}