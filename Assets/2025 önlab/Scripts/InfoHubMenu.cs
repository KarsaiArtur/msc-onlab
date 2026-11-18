using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class InfoHubMenu : MonoBehaviour
{
    [SerializeField] List<InfoHubView> views = new List<InfoHubView>();
    [SerializeField] InfoHub infoHub;
    [SerializeField] SwitchViewButton menuButtonPrefab;
    [SerializeField] RectTransform menuButtonContainer;
    [SerializeField] RectTransform selectedButtonBackground;
    [SerializeField] float initialSelectedY = -37.5f;
    [SerializeField] float buttonSpacing = 75f;
    [SerializeField] float selectionAnimationDuration = 0.2f;
    [SerializeField] RectTransform infoHubMenuHeader;
    [SerializeField] RectTransform menuButton;

    private List<SwitchViewButton> menubuttons;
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


    void Start()
    {
        InitListeners();
        menubuttons = new();
        foreach (var view in views)
        {
            var viewButton = Instantiate(menuButtonPrefab, menuButtonContainer);
            viewButton.SetView(view);
            Utilities.ResetTransform(viewButton.transform, view.transform);
            menubuttons.Add(viewButton);
            int index = menubuttons.Count - 1;
            viewButton.AddListener(() =>
            {
                SelectButton(index);
            });
        }
        
        if (menubuttons.Count > 0)
        {
            SelectButton(0, false);
        } else
        {
            this.gameObject.SetActive(false);
        }
        
        OnPartyChanged(EventArgs.Empty);

        var isAuthenticated = playerPresenter.IsAuthenticated();
        if (!isAuthenticated)
        {
            this.gameObject.SetActive(false);
        }
    }

    public void SetDirection(bool isLeft)
    {
        float direction = isLeft ? 1f : -1f;

        var containerPosition = menuButton.anchoredPosition;
        containerPosition.x = Mathf.Abs(containerPosition.x) * direction;
        menuButton.anchoredPosition = containerPosition;

        var headerPosition = infoHubMenuHeader.anchoredPosition;
        headerPosition.x = Mathf.Abs(headerPosition.x) * direction;
        infoHubMenuHeader.anchoredPosition = headerPosition;
    }

    private void SelectButton(int index, bool animated = true)
    {
        float targetY = initialSelectedY - index * buttonSpacing;

        selectedButtonBackground.DOKill();

        if (animated)
        {
            selectedButtonBackground.DOAnchorPosY(
                targetY,
                selectionAnimationDuration
            ).SetEase(Ease.OutQuad);
        }
        else
        {
            var position = selectedButtonBackground.anchoredPosition;
            position.y = targetY;
            selectedButtonBackground.anchoredPosition = position;
        }
    }

    public void OnUserLoggedin(UserLoggedinEventArgs args)
    {
        if (args.success)
        {
            this.gameObject.SetActive(true);
        }
    }

    public void OnUserLoggedout(EventArgs args)
    {
        this.gameObject.SetActive(false);

        if (menubuttons.Count > 0)
        {
            SelectButton(0, false);
        }
    }

    public void OnPartyChanged(EventArgs args)
    {
        var isPartyActive = partyPresenter.IsPartyActive();
        var isInHub = tutorialPresenter.GetTutorialMode() == TutorialMode.Hub;

        if (isPartyActive && isInHub)
        {
            this.gameObject.SetActive(false);

            if (menubuttons.Count > 0)
            {
                SelectButton(0, false);
            }
        } else if (menubuttons.Count > 0)
        {
            this.gameObject.SetActive(true);
        }
    }

    void InitListeners()
    {
        playerPresenter.AddListenerOnUserLoggedin(OnUserLoggedin);
        playerPresenter.AddListenerOnUserLoggedout(OnUserLoggedout);
        partyPresenter.AddListenerOnPartyCreated(OnPartyChanged);
        partyPresenter.AddListenerOnPartyMemberRemoved(OnPartyChanged);
        partyPresenter.AddListenerOnPartyStateChanged(OnPartyChanged);
    }

    void OnDestroy()
    {
        playerPresenter.RemoveListenerOnUserLoggedin(OnUserLoggedin);
        playerPresenter.RemoveListenerOnUserLoggedout(OnUserLoggedout);
        partyPresenter.RemoveListenerOnPartyCreated(OnPartyChanged);
        partyPresenter.RemoveListenerOnPartyMemberRemoved(OnPartyChanged);
        partyPresenter.RemoveListenerOnPartyStateChanged(OnPartyChanged);
    }
}
