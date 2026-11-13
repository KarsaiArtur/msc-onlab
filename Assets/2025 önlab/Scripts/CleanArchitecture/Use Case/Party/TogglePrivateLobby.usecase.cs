using System;

public class TogglePrivateLobbyUsecase
{
    public event Action<PrivateLobbyToggledEventArgs> OnPrivateLobbyToggled;

    private readonly IPartyService _partyService;

    public TogglePrivateLobbyUsecase(IPartyService partyService)
    {
        _partyService = partyService;
    }

    public bool TogglePrivateLobby()
    {
        bool isPrivateLobby = _partyService.TogglePrivateLobby();

        OnPrivateLobbyToggled?.Invoke(
            new PrivateLobbyToggledEventArgs(isPrivateLobby)
        );

        return isPrivateLobby;
    }

    public void SetPrivateLobby(bool isPrivateLobby)
    {
        if (_partyService.IsPrivateLobby() == isPrivateLobby)
            return;

        _partyService.SetPrivateLobby(isPrivateLobby);

        OnPrivateLobbyToggled?.Invoke(
            new PrivateLobbyToggledEventArgs(isPrivateLobby)
        );
    }

    public bool IsPrivateLobby()
    {
        return _partyService.IsPrivateLobby();
    }

    public void OnChange(Action<PrivateLobbyToggledEventArgs> listener)
    {
        OnPrivateLobbyToggled += listener;
    }

    public void RemoveListener(Action<PrivateLobbyToggledEventArgs> listener)
    {
        OnPrivateLobbyToggled -= listener;
    }
}