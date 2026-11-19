
using System;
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
    [SerializeField] InfoHubView partyView;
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
    public PartyPresenter partyPresenter 
    {
        get
        {
            return AppInit.Instance.PartyPresenter;
        }
    }
    public TutorialPresenter tutorialPresenter 
    {
        get
        {
            return AppInit.Instance.TutorialPresenter;
        }
    }
    
    private void Start()
    {
        infoHub = transform.GetComponentInParent<InfoHub>();
        InitListeners();

        var isAuthenticated = playerPresenter.IsAuthenticated();
        bool isPartyActive = partyPresenter.IsPartyActive();
        var isInHub = tutorialPresenter.GetTutorialMode() == TutorialMode.Hub;

        if (!isAuthenticated)
        {
            if (authenticationView != null)
                SetView(authenticationView, null);
        }
        else if (isPartyActive && partyView != null && isInHub)
        {
            SetView(partyView, null);
        }
        else if (defaultView != null)
        {
            SetView(defaultView, null);
        }
    }
    
    private int viewVersion = 0;

    public async Task SetView(InfoHubView view, List<IHViewElement> paramElements)
    {
        int version = ++viewVersion;

        previousViewPrefab = currentViewPrefab;
        currentViewPrefab = view;
        
        currentView?.DestroyView();

        var newView = Instantiate(view, background);
        currentView = newView;

        var transformCopy = Utilities.CopyTransform(newView.transform);
        Utilities.ResetTransformFromCopy(newView.transform, transformCopy);

        var elements = paramElements ?? await newView.GetElements();

        if (version != viewVersion || newView == null)
            return;

        newView.BuildView(elements);
        newView.InitListeners(infoHub);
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

    public void OnUserLoggedout(EventArgs args)
    {
        if (authenticationView != null)
        {
            SetView(authenticationView, null);
        }
    }

    void InitListeners()
    {
        playerPresenter.AddListenerOnUserLoggedin(OnUserLoggedin);
        playerPresenter.AddListenerOnUserLoggedout(OnUserLoggedout);
    }

    void OnDestroy()
    {
        currentView?.DestroyView();
        playerPresenter.RemoveListenerOnUserLoggedin(OnUserLoggedin);
        playerPresenter.RemoveListenerOnUserLoggedout(OnUserLoggedout);
    }
}