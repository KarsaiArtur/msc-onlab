using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class IHAvatarColorRow : IHListViewRow
{
    [SerializeField] Image selectionImage;
    [SerializeField] Image colorImage;
    [SerializeField] Color activeSelectionColor;
    [SerializeField] Color inactiveSelectionColor;
    [SerializeField] Button button;

    AvatarColorType avatarColorType;

    public ProfilePresenter profilePresenter
    {
        get
        {
            return AppInit.Instance.ProfilePresenter;
        }
    }

    void Awake()
    {
        button.onClick.AddListener(SelectAvatarColor);
    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHAvatarColor avatarColor)
        {
            BuildRow(avatarColor);
        }
        else
        {
            Debug.LogError("IHAvatarColorRow csak IHAvatarColor elemekkel használható!");
        }
    }

    private void BuildRow(IHAvatarColor avatarColor)
    {
        avatarColorType = avatarColor.avatarColor.ColorType;
        colorImage.color = avatarColor.avatarColor.Color;

        UpdateSelection();
    }

    public override Task<List<IHViewElement>> GetElements()
    {
        return Task.FromResult(new List<IHViewElement>());
    }

    private void SelectAvatarColor()
    {
        profilePresenter.SetAvatarColor(avatarColorType);
    }

    private void OnAvatarColorChanged(AvatarColorChangedEventArgs args)
    {
        UpdateSelection();
    }

    private void OnAvatarColorTargetChanged(EventArgs args)
    {
        UpdateSelection();
    }

    private void UpdateSelection()
    {
        var primaryColor = profilePresenter.GetPrimaryColor();
        var secondaryColor = profilePresenter.GetSecondaryColor();
        var activeTarget = profilePresenter.GetAvatarColorTarget();

        bool isPrimary = avatarColorType == primaryColor;
        bool isSecondary = avatarColorType == secondaryColor;

        bool isSelected = isPrimary || isSecondary;

        selectionImage.enabled = isSelected;

        if (!isSelected) return;

        bool isActive = activeTarget == AvatarColorTarget.PRIMARY
            ? isPrimary
            : isSecondary;

        selectionImage.color = isActive
            ? activeSelectionColor
            : inactiveSelectionColor;
    }

    public override void InitListeners()
    {
        base.InitListeners();

        profilePresenter.AddListenerOnAvatarColorChanged(OnAvatarColorChanged);
        profilePresenter.AddListenerOnAvatarColorTargetChanged(OnAvatarColorTargetChanged);
    }

    public override void DisposeListeners()
    {
        base.DisposeListeners();

        profilePresenter.RemoveListenerOnAvatarColorChanged(OnAvatarColorChanged);
        profilePresenter.RemoveListenerOnAvatarColorTargetChanged(OnAvatarColorTargetChanged);
    }

    void OnDestroy()
    {
        button.onClick.RemoveListener(SelectAvatarColor);
    }
}