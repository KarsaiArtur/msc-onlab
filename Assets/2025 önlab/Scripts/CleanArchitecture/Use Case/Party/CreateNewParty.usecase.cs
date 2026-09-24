using System;
using UnityEngine;

public class CreateNewPartyUsecase
{
    public event Action<EventArgs> OnPartyCreated;
    private readonly IPartyService _partyService;
    private readonly IPlayerService _playerService;
    private readonly ITutorialService _tutorialService;
    public CreateNewPartyUsecase(IPartyService service, IPlayerService playerService, ITutorialService tutorialService)
    {
        _partyService = service;
        _playerService = playerService;
        _tutorialService = tutorialService;
    }

    public void CreateNewParty()
    {
        var selectedTutorial = _tutorialService.GetTutorial();

        var player = _playerService.GetCurrentPlayer();
        var partyMember = PartyMemberDto.CreateFromPlayerDto(player, PartyRole.Student);
        _partyService.CreateNewParty(partyMember, selectedTutorial.id);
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