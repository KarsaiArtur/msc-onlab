using System;
using UnityEngine;

public class CreateNewPartyUsecase
{
    public event Action<EventArgs> OnPartyCreated;
    private readonly IPartyService _partyService;
    private readonly IPlayerService _playerService;
    public CreateNewPartyUsecase(IPartyService service, IPlayerService playerService)
    {
        _partyService = service;
        _playerService = playerService;
    }

    public void CreateNewParty()
    {
        var player = _playerService.GetCurrentPlayer();
        var partyMember = PartyMemberDto.CreateFromPlayerDto(player, PartyRole.Student);
        _partyService.CreateNewParty(partyMember);
        OnPartyCreated?.Invoke(new EventArgs());
    }
    
    public void OnChange(Action<EventArgs> listener)
    {
        OnPartyCreated += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnPartyCreated -= listener;
    }
}