using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHCustomObjectSharedUserRow : IHListViewRow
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

    IHCustomObjectSharedUser user;

    public CustomObjectSharePresenter customObjectSharePresenter
    {
        get
        {
            return AppInit.Instance.CustomObjectSharePresenter;
        }
    }

    public CustomObjectPresenter customObjectPresenter
    {
        get
        {
            return AppInit.Instance.CustomObjectPresenter;
        }
    }

    void Awake()
    {
        accessLevelSwitchButton.onClick.AddListener(ToggleAccessLevel);
        removeButton.onClick.AddListener(RemoveShare);
    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHCustomObjectSharedUser sharedUser)
        {
            BuildRow(sharedUser);
        }
        else
        {
            Debug.LogError(
                "IHCustomObjectSharedUserRow csak IHCustomObjectSharedUser elemekkel használható!"
            );
        }
    }

    private void BuildRow(IHCustomObjectSharedUser sharedUser)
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
        accessLevelSwitch.SetActive(false);

        editAccessLevelLabel.color = disabledContentColor;
        playAccessLevelLabel.color = disabledContentColor;
        switchBackgroundImage.color = disabledBackgroundColor;
    }

    public override async Task<List<IHViewElement>> GetElements()
    {
        var customObject = customObjectPresenter.GetCustomObject();

        if (customObject == null)
            return new List<IHViewElement>();

        List<CustomObjectSharedUserDto> sharedUsers =
            await customObjectSharePresenter.LoadSharedUsers(customObject._id);

        var elements = new List<IHViewElement>
        {
            new IHCustomObjectSharedUser
            {
                userData = customObject.createdBy,
                isOwner = true
            }
        };

        elements.AddRange(
            sharedUsers.Select(
                sharedUser => IHCustomObjectSharedUser.FromDto(sharedUser) as IHViewElement
            )
        );

        return elements;
    }

    public override void RowsLoaded(List<IHViewElement> elements) { }

    private void ChangeAccessLevelSwitch(
        AccessLevel accessLevel,
        bool useAnimation = true)
    {
        var pos = accessLevel == AccessLevel.EDIT ? 20 : -20;

        accessLevelSwitch.transform.DOLocalMoveX(
            pos,
            useAnimation ? 0.2f : 0f
        );

        editAccessLevelLabel.color =
            accessLevel == AccessLevel.EDIT
                ? Color.white
                : disabledContentColor;

        playAccessLevelLabel.color =
            accessLevel == AccessLevel.PLAY
                ? Color.white
                : disabledContentColor;
    }

    private void ToggleAccessLevel()
    {
        customObjectSharePresenter.ToggleAccessLevel(user.userData._id);
    }

    private void RemoveShare()
    {
        customObjectSharePresenter.RemoveShare(user.userData._id);
    }

    public override void InitListeners()
    {
        customObjectSharePresenter.AddListenerOnAccessLevelChanged(
            OnAccessLevelChanged
        );
    }

    public override void DisposeListeners()
    {
        customObjectSharePresenter.RemoveListenerOnAccessLevelChanged(
            OnAccessLevelChanged
        );
    }

    private void OnAccessLevelChanged(CustomObjectAccessLevelChangedEventArgs args)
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