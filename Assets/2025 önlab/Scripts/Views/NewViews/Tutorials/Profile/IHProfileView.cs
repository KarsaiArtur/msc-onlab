using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHProfileView : InfoHubView
{
    [SerializeField] IHListView avatarIconListView;
    [SerializeField] IHListView avatarColorListView;
    [SerializeField] Image avatarImage;
    [SerializeField] Image avatarImageBackground;
    [SerializeField] Image playerPreviewPrimaryImage;
    [SerializeField] Image playerPreviewSecondaryImage;
    [SerializeField] CustomInput userNameInput;

    [SerializeField] Button avatarColorSwitchButton;
    [SerializeField] GameObject avatarColorSwitch;
    [SerializeField] TextMeshProUGUI primaryColorLabel;
    [SerializeField] TextMeshProUGUI secondaryColorLabel;
    [SerializeField] Color inactiveLabelColor;
    [SerializeField] Button saveButton;

    [SerializeField] TextMeshProUGUI memberSinceText;
    [SerializeField] TextMeshProUGUI createdTutorialsText;
    [SerializeField] TextMeshProUGUI addedTutorialsText;
    [SerializeField] TextMeshProUGUI completedTutorialsText;
    [SerializeField] TextMeshProUGUI friendsTutorialsText;
    [SerializeField] TextMeshProUGUI createdCustomObjectsText;
    [SerializeField] TextMeshProUGUI addedCustomObjectsText;
    [SerializeField] Button logoutButton;
    bool isLoading;

    public ProfilePresenter profilePresenter
    {
        get
        {
            return AppInit.Instance.ProfilePresenter;
        }
    }

    public PlayerPresenter playerPresenter
    {
        get
        {
            return AppInit.Instance.PlayerPresenter;
        }
    }

    void Awake()
    {
        profilePresenter.SetUser();
        avatarColorSwitchButton.onClick.AddListener(ToggleAvatarColorTarget);
        saveButton.onClick.AddListener(SaveProfile);
        logoutButton.onClick.AddListener(Logout);
    }

    public void BuildSettingsPanel()
    {
        var player = profilePresenter.GetPlayer();
        if (player != null)
        {
            userNameInput.SetTextWithoutNotify(player.name);
        }

        var selectedIconType = profilePresenter.GetAvatarIcon();

        var avatarIconElements = AvatarHelper.Instance.GetAvatarIcons()
            .Select(icon => IHAvatarIcon.FromSprite(icon, selectedIconType == icon.IconType))
            .ToList<IHViewElement>();

        avatarIconListView.BuildView(avatarIconElements);

        var avatarColorElements = AvatarHelper.Instance.GetAvatarColors()
            .Select(color => IHAvatarColor.FromColor(
                color,
                color.ColorType == profilePresenter.GetPrimaryColor() || color.ColorType == profilePresenter.GetSecondaryColor()
            ))
            .ToList<IHViewElement>();

        avatarColorListView.BuildView(avatarColorElements);

        avatarImage.sprite = AvatarHelper.Instance.GetSprite(selectedIconType);

        UpdateAvatarColors();
        ChangeAvatarColorSwitch(profilePresenter.GetAvatarColorTarget(), false);
    }

    public async void BuildStatisticsPanel()
    {
        var statistics = await profilePresenter.GetUserTutorialsStatistics();

        memberSinceText.text = statistics.memberSince.ToString("MMMM dd, yyyy", CultureInfo.GetCultureInfo("en-US"));
        createdTutorialsText.text = statistics.createdTutorials.ToString();
        addedTutorialsText.text = statistics.addedTutorials.ToString();
        completedTutorialsText.text = statistics.completedTutorials.ToString();
        friendsTutorialsText.text = statistics.friends.ToString();
        createdCustomObjectsText.text = statistics.createdCustomObjects.ToString();
        addedCustomObjectsText.text = statistics.addedCustomObjects.ToString();
    }

    public override void BuildView(List<IHViewElement> elements)
    {
        BuildSettingsPanel();
        BuildStatisticsPanel();
    }

    private async void SaveProfile()
    {
        if (isLoading) return;

        isLoading = true;
        saveButton.interactable = false;
        logoutButton.interactable = false;

        try
        {
            await profilePresenter.SaveProfile(userNameInput.text);
        }
        catch (Exception ex)
        {
            Debug.LogError($"Failed to save profile: {ex.Message}");
        }
        finally
        {
            if (this != null)
            {
                isLoading = false;
                saveButton.interactable = true;
                logoutButton.interactable = true;
                await playerPresenter.RefreshCurrentPlayer();
                profilePresenter.SetUser();
                BuildSettingsPanel();
            }
        }
    }

    private void Logout()
    {
        playerPresenter.Logout();
    }

    public override void ReBuildView(List<IHViewElement> elements)
    {
        BuildView(elements);
    }

    private void ToggleAvatarColorTarget()
    {
        profilePresenter.ToggleAvatarColorTarget();
    }

    private void ChangeAvatarColorSwitch(AvatarColorTarget target, bool useAnimation = true)
    {
        var pos = target == AvatarColorTarget.SECONDARY ? 25 : -25;

        avatarColorSwitch.transform.DOLocalMoveX(pos, useAnimation ? 0.2f : 0f);

        primaryColorLabel.color = target == AvatarColorTarget.PRIMARY
            ? Color.white
            : inactiveLabelColor;

        secondaryColorLabel.color = target == AvatarColorTarget.SECONDARY
            ? Color.white
            : inactiveLabelColor;
    }

    private void UpdateAvatarColors()
    {
        var primaryColor = profilePresenter.GetPrimaryColor();
        var secondaryColor = profilePresenter.GetSecondaryColor();

        avatarImage.color = GetColor(primaryColor);
        avatarImageBackground.color = GetColor(secondaryColor);
        playerPreviewPrimaryImage.color = GetColor(primaryColor);
        playerPreviewSecondaryImage.color = GetColor(secondaryColor);
    }

    private Color GetColor(AvatarColorType colorType)
    {
        return AvatarHelper.Instance.GetColor(colorType);
    }

    private void OnAvatarIconChanged(AvatarIconChangedEventArgs args)
    {
        avatarImage.sprite = AvatarHelper.Instance.GetSprite(args.avatarIconType);
    }

    private void OnAvatarColorChanged(AvatarColorChangedEventArgs args)
    {
        UpdateAvatarColors();
    }

    private void OnAvatarColorTargetChanged(EventArgs args)
    {
        ChangeAvatarColorSwitch(profilePresenter.GetAvatarColorTarget());
    }

    public override void InitListeners(InfoHub infoHub)
    {
        base.InitListeners(infoHub);

        avatarIconListView.InitListeners(infoHub);
        avatarColorListView.InitListeners(infoHub);

        profilePresenter.AddListenerOnAvatarIconChanged(OnAvatarIconChanged);
        profilePresenter.AddListenerOnAvatarColorChanged(OnAvatarColorChanged);
        profilePresenter.AddListenerOnAvatarColorTargetChanged(OnAvatarColorTargetChanged);
    }

    public override void DisposeListeners()
    {
        avatarIconListView.DisposeListeners();
        avatarColorListView.DisposeListeners();

        profilePresenter.RemoveListenerOnAvatarIconChanged(OnAvatarIconChanged);
        profilePresenter.RemoveListenerOnAvatarColorChanged(OnAvatarColorChanged);
        profilePresenter.RemoveListenerOnAvatarColorTargetChanged(OnAvatarColorTargetChanged);

        base.DisposeListeners();
    }

    public override void DestroyView()
    {
        avatarColorSwitch.transform.DOKill();

        avatarIconListView.DestroyView();
        avatarColorListView.DestroyView();

        base.DestroyView();
    }

    void OnDestroy()
    {
        avatarColorSwitchButton.onClick.RemoveListener(ToggleAvatarColorTarget);
    }
}