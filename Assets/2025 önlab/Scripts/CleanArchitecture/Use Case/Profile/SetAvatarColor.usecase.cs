using System;

public class SetAvatarColorUsecase
{
    private readonly IProfileService _profileService;
    public event Action<AvatarColorChangedEventArgs> OnAvatarColorChanged;

    public SetAvatarColorUsecase(IProfileService profileService)
    {
        _profileService = profileService;
    }

    public void SetAvatarColor(AvatarColorType avatarColorType)
    {
        var target = _profileService.GetSelectedColorTarget();

        if (target == AvatarColorTarget.PRIMARY)
        {
            SetAvatarPrimaryColor(avatarColorType);
        }
        else
        {
            SetAvatarSecondaryColor(avatarColorType);
        }
    }

    public void SetAvatarPrimaryColor(AvatarColorType avatarColorType)
    {
        if (_profileService.GetPlayer() == null) return;
        if (_profileService.GetPrimaryColor() == avatarColorType) return;
        if (_profileService.GetSecondaryColor() == avatarColorType) return;

        _profileService.SetPrimaryColor(avatarColorType);
        OnAvatarColorChanged?.Invoke(new AvatarColorChangedEventArgs(avatarColorType));
    }

    public void SetAvatarSecondaryColor(AvatarColorType avatarColorType)
    {
        if (_profileService.GetPlayer() == null) return;
        if (_profileService.GetSecondaryColor() == avatarColorType) return;
        if (_profileService.GetPrimaryColor() == avatarColorType) return;

        _profileService.SetSecondaryColor(avatarColorType);
        OnAvatarColorChanged?.Invoke(new AvatarColorChangedEventArgs(avatarColorType));
    }

    public AvatarColorType GetAvatarPrimaryColor()
    {
        return _profileService.GetPrimaryColor();
    }

    public AvatarColorType GetAvatarSecondaryColor()
    {
        return _profileService.GetSecondaryColor();
    }

    public AvatarColorType GetSelectedAvatarColor()
    {
        return _profileService.GetSelectedAvatarColor();
    }

    public void OnChange(Action<AvatarColorChangedEventArgs> listener)
    {
        OnAvatarColorChanged += listener;
    }

    public void RemoveListener(Action<AvatarColorChangedEventArgs> listener)
    {
        OnAvatarColorChanged -= listener;
    }
}