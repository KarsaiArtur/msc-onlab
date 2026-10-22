using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class IHAvatarIconRow : IHListViewRow
{
    [SerializeField] Image backgroundImage;
    [SerializeField] Image iconImage;
    [SerializeField] Color defaultColor;
    [SerializeField] Color selectedColor;
    [SerializeField] Button button;

    AvatarIconType avatarIconType;

    public ProfilePresenter profilePresenter
    {
        get
        {
            return AppInit.Instance.ProfilePresenter;
        }
    }

    void Awake()
    {
        button.onClick.AddListener(SelectAvatarIcon);
    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHAvatarIcon avatarIcon)
        {
            BuildRow(avatarIcon);
        }
        else
        {
            Debug.LogError("IHAvatarIconRow csak IHAvatarIcon elemekkel használható!");
        }
    }

    private void BuildRow(IHAvatarIcon avatarIcon)
    {
        avatarIconType = avatarIcon.avatarIcon.IconType;
        iconImage.sprite = avatarIcon.avatarIcon.Sprite;

        SetSelected(avatarIcon.isSelected);
    }

    public override Task<List<IHViewElement>> GetElements()
    {
        return Task.FromResult(new List<IHViewElement>());
    }

    private void SelectAvatarIcon()
    {
        profilePresenter.SetAvatarIcon(avatarIconType);
    }

    private void OnAvatarIconChanged(AvatarIconChangedEventArgs args)
    {
        SetSelected(args.avatarIconType == avatarIconType);
    }

    private void SetSelected(bool isSelected)
    {
        backgroundImage.color = isSelected ? selectedColor : defaultColor;
    }

    public override void InitListeners()
    {
        base.InitListeners();

        profilePresenter.AddListenerOnAvatarIconChanged(OnAvatarIconChanged);
    }

    public override void DisposeListeners()
    {
        base.DisposeListeners();

        profilePresenter.RemoveListenerOnAvatarIconChanged(OnAvatarIconChanged);
    }

    void OnDestroy()
    {
        button.onClick.RemoveListener(SelectAvatarIcon);
    }
}