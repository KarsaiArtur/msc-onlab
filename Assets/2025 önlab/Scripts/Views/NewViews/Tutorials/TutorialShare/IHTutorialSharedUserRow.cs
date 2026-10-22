using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHTutorialSharedUserRow : IHListViewRow
{
    [SerializeField] TextMeshProUGUI userNameText;
    [SerializeField] GameObject ownerIndicator;
    [SerializeField] GameObject accessLevelSwitch;
    [SerializeField] Button accessLevelSwitchButton;
    [SerializeField] Button removeButton;
    [SerializeField] TextMeshProUGUI editAccessLevelLabel;
    [SerializeField] TextMeshProUGUI playAccessLevelLabel;
    [SerializeField] Image switchBackgroundImage;
    [SerializeField] Color disabledBackgroundColor;
    [SerializeField] Color disabledContentColor;
    [SerializeField] IHAvatarWidget avatarWidget;

    IHTutorialSharedUser user;

    public TutorialSharePresenter tutorialSharePresenter
    {
        get
        {
            return AppInit.Instance.TutorialSharePresenter;
        }
    }

    public TutorialPresenter tutorialPresenter
    {
        get
        {
            return AppInit.Instance.TutorialPresenter;
        }
    }

    void Awake()
    {
        accessLevelSwitchButton.onClick.AddListener(ToggleAccessLevel);
        removeButton.onClick.AddListener(RemoveShare);
    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHTutorialSharedUser sharedUser)
        {
            BuildRow(sharedUser);
        }
        else
        {
            Debug.LogError("IHTutorialSharedUserRow csak IHTutorialSharedUser elemekkel használható!");
        }
    }

    private void BuildRow(IHTutorialSharedUser sharedUser)
    {
        user = sharedUser;

        avatarWidget.Initialize(user.userData);
        userNameText.text = user.userData.name;
        ownerIndicator.SetActive(user.isOwner);
        removeButton.gameObject.SetActive(!user.isOwner);

        ChangeAccessLevelSwitch(user.accessLevel, false);
        if (user.isOwner)
        {
            BuildRowForOwner();
        }
    }

    private void BuildRowForOwner()
    {
        accessLevelSwitchButton.interactable = false;
        accessLevelSwitch.gameObject.SetActive(false);

        editAccessLevelLabel.color = disabledContentColor;
        playAccessLevelLabel.color = disabledContentColor;
        switchBackgroundImage.color = disabledBackgroundColor;
    }

    public override async Task<List<IHViewElement>> GetElements()
    {
        var tutorial = tutorialPresenter.GetTutorial();
        if (tutorial == null) return new List<IHViewElement>();

        List<TutorialSharedUserDto> sharedUsers = await tutorialSharePresenter.LoadSharedUsers(tutorial.id);
        var elements = new List<IHViewElement>
        {
          new IHTutorialSharedUser
          {
            userData = tutorial.createdBy,
            isOwner = true
          }
        };

        elements.AddRange(sharedUsers.Select(sharedUser => IHTutorialSharedUser.FromDto(sharedUser) as IHViewElement));

        return elements;
    }

    public override void RowsLoaded(List<IHViewElement> elements) { }

    private void ChangeAccessLevelSwitch(TutorialAccessLevel accessLevel, bool useAnimation = true)
    {
        var pos = accessLevel == TutorialAccessLevel.EDIT ? 20 : -20;
        accessLevelSwitch.transform.DOLocalMoveX(pos, useAnimation ? 0.2f : 0f);

        editAccessLevelLabel.color = accessLevel == TutorialAccessLevel.EDIT ? Color.white : disabledContentColor;
        playAccessLevelLabel.color = accessLevel == TutorialAccessLevel.PLAY ? Color.white : disabledContentColor;
    }

    private void ToggleAccessLevel()
    {
        tutorialSharePresenter.ToggleAccessLevel(user.userData._id);
    }

    private void RemoveShare()
    {
        tutorialSharePresenter.RemoveShare(user.userData._id);
    }

    public override void InitListeners()
    {
        tutorialSharePresenter.AddListenerOnAccessLevelChanged(OnAccessLevelChanged);
    }

    public override void DisposeListeners()
    {
        tutorialSharePresenter.RemoveListenerOnAccessLevelChanged(OnAccessLevelChanged);
    }

    public void OnAccessLevelChanged(TutorialAccessLevelChangedEventArgs args)
    {
        if (args.userId == user?.userData._id)
        {
            user.accessLevel = args.accessLevel;
            ChangeAccessLevelSwitch(user.accessLevel);
        }
    }

    void OnDestroy()
    {
        accessLevelSwitch.transform.DOKill();
    }
}