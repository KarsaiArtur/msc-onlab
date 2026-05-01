using System.Collections.Generic;
using UnityEngine;

public class PartyService : IPartyService
{
    private Repository<PlayerDto> _partyMembersRepository;
    private string _partyLeaderId;

    public PartyService(Repository<PlayerDto> repository)
    {
        _partyMembersRepository = repository;
    }

    public void CreateNewParty(PlayerDto playerData)
    {
        _partyLeaderId = playerData.id;
        _partyMembersRepository.AddItem(playerData);
    }

    public void RemovePlayer(string playerId)
    {
        _partyMembersRepository.DeleteItemById(playerId);
    }

    public void AddPlayer(PlayerDto playerData)
    {
        _partyMembersRepository.AddItem(playerData);
    }

    public List<PlayerDto> GetPartyMembers()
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
}