using System.Collections.Generic;

public interface IPartyService
{
    void CreateNewParty(PlayerDto playerData);
    void AddPlayer(PlayerDto playerData);
    void RemovePlayer(string playerId);
    List<PlayerDto> GetPartyMembers();
    bool IsPartyLeader(string playerId);
    bool IsPartyActive();
}