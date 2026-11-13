using System;

public class SetPlayerTypeUsecase
{
    public event Action<PartyMemberPlayerTypeChangedEventArgs> OnPlayerTypeChanged;
    private readonly IPartyService _service;
    public SetPlayerTypeUsecase(IPartyService service)
    {
        _service = service;
    }

    public void SetPlayerType(string playerId, CoopTaskPlayerType playerType)
    {
        _service.SetPlayerType(playerId, playerType);
        OnPlayerTypeChanged?.Invoke(new PartyMemberPlayerTypeChangedEventArgs(playerId, playerType));
    }

    public void OnChange(Action<PartyMemberPlayerTypeChangedEventArgs> listener)
    {
        OnPlayerTypeChanged += listener;
    }

    public void RemoveListener(Action<PartyMemberPlayerTypeChangedEventArgs> listener)
    {
        OnPlayerTypeChanged -= listener;
    }
}