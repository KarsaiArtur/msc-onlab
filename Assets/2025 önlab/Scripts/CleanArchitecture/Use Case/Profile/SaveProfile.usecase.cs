using System;
using System.Threading.Tasks;

public class SaveProfileUsecase
{
    private readonly IProfileService _profileService;

    public event Action<EventArgs> OnProfileSaved;

    public SaveProfileUsecase(IProfileService profileService)
    {
        _profileService = profileService;
    }

    public async Task Save(string userName)
    {
        if (string.IsNullOrWhiteSpace(userName))
        {
            throw new ArgumentException("Username cannot be empty");
        }

        _profileService.SetName(userName.Trim());

        await _profileService.SaveProfile();

        OnProfileSaved?.Invoke(new EventArgs());
    }

    public void OnChange(Action<EventArgs> listener)
    {
        OnProfileSaved += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnProfileSaved -= listener;
    }
}