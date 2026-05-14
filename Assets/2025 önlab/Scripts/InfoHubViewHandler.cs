
using System.Collections.Generic;
using System.Threading.Tasks;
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
    [SerializeField] InfoHubView authenticationView;
    public PlayerPresenter playerPresenter 
    {
        get
        {
            return AppInit.Instance.PlayerPresenter;
        }
    }
    
    private void Start()
    {
        infoHub = transform.GetComponentInParent<InfoHub>();
        InitListeners();

        var isAuthenticated = playerPresenter.IsAuthenticated();
        if (defaultView != null && isAuthenticated)
        {
            SetView(defaultView, null);
        } else if (authenticationView != null && !isAuthenticated)
        {
            SetView(authenticationView, null);
        }
    }
    
    public async Task SetView(InfoHubView view, List<IHViewElement> paramElements)
    {
        previousViewPrefab = currentViewPrefab;
        currentViewPrefab = view;

        currentView?.DestroyView();

        currentView = Instantiate(view, background);
        
        var transformCopy = Utilities.CopyTransform(currentView.transform);
        Utilities.ResetTransformFromCopy(currentView.transform, transformCopy);
        
        //view.InitListeners(infoHub);
        var elements = await view.GetElements();
        currentView.BuildView(paramElements ?? elements);
        currentView.InitListeners(infoHub);
    }

    public async Task GoBackView()
    {
        if (previousViewPrefab != null)
        {
            await SetView(previousViewPrefab, null);
        }
    }

    public async Task RebuildCurrentView()
    {
        if (currentView != null)
        {
            var elements = await currentView.GetElements();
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

    public void OnUserLoggedin(UserLoggedinEventArgs args)
    {
        if (args.success)
        {
            SetView(defaultView, null);
        }
    }

    void InitListeners()
    {
        playerPresenter.AddListenerOnUserLoggedin(OnUserLoggedin);
    }

    void OnDestroy()
    {
        playerPresenter.RemoveListenerOnUserLoggedin(OnUserLoggedin);
    }
}