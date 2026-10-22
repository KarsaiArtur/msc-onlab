using System;
using System.Threading.Tasks;
using UnityEngine;

public class ProfilePresenter : MonoBehaviour
{
    private SetAvatarIconUsecase _setAvatarIconUsecase;
    private SetAvatarColorUsecase _setAvatarColorUsecase;
    private SetAvatarColorTargetUsecase _setAvatarColorTargetUsecase;
    private SetUserUsecase _setUserUsecase;
    private SetUserNameUsecase _setUserNameUsecase;
    private SaveProfileUsecase _saveProfileUsecase;
    private GetUserTutorialsStatisticsUsecase _getUserStatisticsUsecase;

    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void SetUsecases(
        SetAvatarIconUsecase setAvatarIconUsecase,
        SetAvatarColorUsecase setAvatarColorUsecase,
        SetUserUsecase setUserUsecase,
        SetAvatarColorTargetUsecase setAvatarColorTargetUsecase,
        SetUserNameUsecase setUserNameUsecase,
        SaveProfileUsecase saveProfileUsecase,
        GetUserTutorialsStatisticsUsecase getUserStatisticsUsecase
    )
    {
        _setAvatarIconUsecase = setAvatarIconUsecase;
        _setAvatarColorUsecase = setAvatarColorUsecase;
        _setAvatarColorTargetUsecase = setAvatarColorTargetUsecase;
        _setUserUsecase = setUserUsecase;
        _setUserNameUsecase = setUserNameUsecase;
        _saveProfileUsecase = saveProfileUsecase;
        _getUserStatisticsUsecase = getUserStatisticsUsecase;
    }


    public void SetUser()
    {
        _setUserUsecase.SetUser();
    }

    public PlayerDto GetPlayer()
    {
        return _setUserUsecase.GetPlayer();
    }

    public void SetName(string name)
    {
        _setUserNameUsecase.SetName(name);
    }

    public void SetAvatarIcon(AvatarIconType avatarIconType)
    {
        _setAvatarIconUsecase.SetAvatarIcon(avatarIconType);
    }

    public AvatarIconType GetAvatarIcon()
    {
        return _setAvatarIconUsecase.GetAvatarIcon();
    }

    public void SetAvatarColor(AvatarColorType avatarColorType)
    {
        _setAvatarColorUsecase.SetAvatarColor(avatarColorType);
    }

    public void SetAvatarPrimaryColor(AvatarColorType avatarColorType)
    {
        _setAvatarColorUsecase.SetAvatarPrimaryColor(avatarColorType);
    }

    public void SetAvatarSecondaryColor(AvatarColorType avatarColorType)
    {
        _setAvatarColorUsecase.SetAvatarSecondaryColor(avatarColorType);
    }

    public AvatarColorType GetPrimaryColor()
    {
        return _setAvatarColorUsecase.GetAvatarPrimaryColor();
    }

    public AvatarColorType GetSecondaryColor()
    {
        return _setAvatarColorUsecase.GetAvatarSecondaryColor();
    }

    public AvatarColorType GetSelectedAvatarColor()
    {
        return _setAvatarColorUsecase.GetSelectedAvatarColor();
    }

    public void SetAvatarColorTarget(AvatarColorTarget target)
    {
        _setAvatarColorTargetUsecase.SetAvatarColorTarget(target);
    }

    public void ToggleAvatarColorTarget()
    {
        _setAvatarColorTargetUsecase.ToggleAvatarColorTarget();
    }

    public AvatarColorTarget GetAvatarColorTarget()
    {
        return _setAvatarColorTargetUsecase.GetAvatarColorTarget();
    }

    public async Task SaveProfile(string userName)
    {
        await _saveProfileUsecase.Save(userName);
    }

    public async Task<UserStatisticsDto> GetUserTutorialsStatistics()
    {
        return await _getUserStatisticsUsecase.GetUserTutorialsStatistics();
    }

    // Add Listeners
    public void AddListenerOnAvatarIconChanged(Action<AvatarIconChangedEventArgs> listener)
    {
        _setAvatarIconUsecase.OnChange(listener);
    }

    public void AddListenerOnAvatarColorChanged(Action<AvatarColorChangedEventArgs> listener)
    {
        _setAvatarColorUsecase.OnChange(listener);
    }

    public void AddListenerOnAvatarColorTargetChanged(Action<EventArgs> listener)
    {
        _setAvatarColorTargetUsecase.OnChange(listener);
    }

    public void AddListenerOnProfileSaved(Action<EventArgs> listener)
    {
        _saveProfileUsecase.OnChange(listener);
    }

    // Remove Listeners
    public void RemoveListenerOnAvatarIconChanged(Action<AvatarIconChangedEventArgs> listener)
    {
        _setAvatarIconUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnAvatarColorChanged(Action<AvatarColorChangedEventArgs> listener)
    {
        _setAvatarColorUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnAvatarColorTargetChanged(Action<EventArgs> listener)
    {
        _setAvatarColorTargetUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnProfileSaved(Action<EventArgs> listener)
    {
        _saveProfileUsecase.RemoveListener(listener);
    }
}