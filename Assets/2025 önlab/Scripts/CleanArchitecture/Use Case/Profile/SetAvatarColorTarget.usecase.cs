using System;

public class SetAvatarColorTargetUsecase
{
    private readonly IProfileService _profileService;

    public event Action<EventArgs> OnAvatarColorTargetChanged;

    public SetAvatarColorTargetUsecase(IProfileService profileService)
    {
        _profileService = profileService;
    }

    public void SetAvatarColorTarget(AvatarColorTarget target)
    {
        if (_profileService.GetSelectedColorTarget() == target) return;

        _profileService.SetSelectedColorTarget(target);
        OnAvatarColorTargetChanged?.Invoke(EventArgs.Empty);
    }

    public void ToggleAvatarColorTarget()
    {
        var currentTarget = _profileService.GetSelectedColorTarget();

        SetAvatarColorTarget(
            currentTarget == AvatarColorTarget.PRIMARY
                ? AvatarColorTarget.SECONDARY
                : AvatarColorTarget.PRIMARY
        );
    }

    public AvatarColorTarget GetAvatarColorTarget()
    {
        return _profileService.GetSelectedColorTarget();
    }

    public void OnChange(Action<EventArgs> listener)
    {
        OnAvatarColorTargetChanged += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnAvatarColorTargetChanged -= listener;
    }
}