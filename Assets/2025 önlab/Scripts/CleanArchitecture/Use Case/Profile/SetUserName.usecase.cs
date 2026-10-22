using System;

public class SetUserNameUsecase
{
    private readonly IProfileService _profileService;

    public SetUserNameUsecase(IProfileService profileService)
    {
        _profileService = profileService;
    }

    public void SetName(string name)
    {
        _profileService.SetName(name);
    }
}