using System;
using System.Collections.Generic;

public class SetRoleUsecase
{
    public event Action<PartyMemberRoleChangedEventArgs> OnRoleChanged;
    private readonly IPartyService _service;
    public SetRoleUsecase(IPartyService service)
    {
        _service = service;
    }

    public void SetRole(string playerId, PartyRole role)
    {
        _service.SetRole(playerId, role);
        OnRoleChanged?.Invoke(new PartyMemberRoleChangedEventArgs(playerId, role));
    }

    public void OnChange(Action<PartyMemberRoleChangedEventArgs> listener)
    {
        OnRoleChanged += listener;
    }

    public void RemoveListener(Action<PartyMemberRoleChangedEventArgs> listener)
    {
        OnRoleChanged -= listener;
    }
}