using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PartyService : IPartyService
{
    private Repository<PartyMemberDto> _partyMembersRepository;
    private string _partyLeaderId;
    private string _partyCode;
    private string _startedTutorialId;
    private string _enteredPartyCode;

    public PartyService(Repository<PartyMemberDto> repository)
    {
        _partyMembersRepository = repository;
    }

    public void CreateNewParty(PartyMemberDto playerData, string startedTutorialId)
    {
        _partyLeaderId = playerData.id;
        _partyCode = PartyCodeUtility.Encode(Variables.PublicId);
        Debug.Log($"New party created with code: {_partyCode}");
        _startedTutorialId = startedTutorialId;
        _partyMembersRepository.AddItem(playerData);
    }

    public void RemovePlayer(string playerId)
    {
        _partyMembersRepository.DeleteItemById(playerId);
    }

    public void DisbandParty()
    {
        _partyCode = null;
        _partyLeaderId = null;
        _startedTutorialId = null;
        _partyMembersRepository.ClearItems();
    }

    public void AddPlayer(PartyMemberDto playerData)
    {
        var playerExists = _partyMembersRepository.GetItems().Any(x => x.id == playerData.id);
        if(!playerExists)
        {
            _partyMembersRepository.AddItem(playerData);
        }
    }

    public List<PartyMemberDto> GetPartyMembers()
    {
        return _partyMembersRepository.GetItems();
    }

    public bool IsPartyLeader(string playerId)
    {
        return _partyLeaderId == playerId;
    }

    public bool IsPartyActive()
    {
        return !string.IsNullOrEmpty(_partyLeaderId);
    }

    public void SetPartyLeader(string playerId)
    {
        _partyLeaderId = playerId;
    }

    public string GetPartyLeader()
    {
        return _partyLeaderId;
    }

    public void SetRole(string playerId, PartyRole role)
    {
        var player = _partyMembersRepository.GetItems().FirstOrDefault(x => x.id == playerId);
        if (player != null)
        {
            player.role = role;
            _partyMembersRepository.UpdateItem(player);
        }
    }

    public void SetPlayerType(string playerId, CoopTaskPlayerType playerType)
    {
        var player = _partyMembersRepository.GetItems().FirstOrDefault(x => x.id == playerId);
        if (player != null)
        {
            player.coopTaskPlayerType = playerType;
            _partyMembersRepository.UpdateItem(player);
        }
    }

    public string GetPartyCode()
    {
        return _partyCode;
    }

    public string GetStartedTutorialId()
    {
        return _startedTutorialId;
    }

    public void SetEnteredPartyCode(string partyCode)
    {
        _enteredPartyCode = partyCode;
    }

    public string GetEnteredPartyCode()
    {
        return _enteredPartyCode;
    }
}