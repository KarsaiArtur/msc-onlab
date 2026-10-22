using System;

public class SetAvatarIconUsecase
{
    private readonly IProfileService _profileService;

    public event Action<AvatarIconChangedEventArgs> OnAvatarIconChanged;

    public SetAvatarIconUsecase(IProfileService profileService)
    {
        _profileService = profileService;
    }

    public void SetAvatarIcon(AvatarIconType avatarIconType)
    {
        if (_profileService.GetPlayer() == null) return;
        if (_profileService.GetAvatarIcon() == avatarIconType) return;

        _profileService.SetAvatarIcon(avatarIconType);
        OnAvatarIconChanged?.Invoke(new AvatarIconChangedEventArgs(avatarIconType));
    }

    public AvatarIconType GetAvatarIcon()
    {
        return _profileService.GetAvatarIcon();
    }

    public void OnChange(Action<AvatarIconChangedEventArgs> listener)
    {
        OnAvatarIconChanged += listener;
    }

    public void RemoveListener(Action<AvatarIconChangedEventArgs> listener)
    {
        OnAvatarIconChanged -= listener;
    }
}