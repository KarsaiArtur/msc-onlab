using System.Collections.Generic;
using UnityEngine;

public class GetPartyDataUsecase
{
    private readonly IPartyService _service;
    private readonly IPlayerService _playerService;
    public GetPartyDataUsecase(IPartyService service, IPlayerService playerService)
    {
        _service = service;
        _playerService = playerService;
    }

    public List<PartyMemberDto> GetPartyMembers()
    {
        return _service.GetPartyMembers();
    }

    public bool IsPartyActive()
    {
        return _service.IsPartyActive();
    }

    public bool IsPartyLeader()
    {
        var currentPlayer = _playerService.GetCurrentPlayer();
        return _service.IsPartyLeader(currentPlayer.id);
    }

    public string GetPartyLeader()
    {
        return _service.GetPartyLeader();
    }

    public void SetPartyLeader(string playerId)
    {
        _service.SetPartyLeader(playerId);
    }

    public string GetPartyCode()
    {
        return _service.GetPartyCode();
    }

    public string GetStartedTutorialId()
    {
        return _service.GetStartedTutorialId();
    }

    public void SetEnteredPartyCode(string partyCode)
    {
        _service.SetEnteredPartyCode(partyCode);
    }

    public string GetEnteredPartyCode()
    {
        return _service.GetEnteredPartyCode();
    }
}