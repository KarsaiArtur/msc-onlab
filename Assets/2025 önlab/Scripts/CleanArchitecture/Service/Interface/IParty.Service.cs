using System.Collections.Generic;

public interface IPartyService
{
    void CreateNewParty(PartyMemberDto playerData, string startedTutorialId);
    void AddPlayer(PartyMemberDto playerData);
    void DisbandParty();
    void RemovePlayer(string playerId);
    List<PartyMemberDto> GetPartyMembers();
    bool IsPartyLeader(string playerId);
    bool IsPartyActive();
    void SetPartyLeader(string playerId);
    string GetPartyLeader();
    void SetRole(string playerId, PartyRole role);
    void SetPlayerType(string playerId, CoopTaskPlayerType playerType);
    string GetPartyCode();
    public string GetStartedTutorialId();
    public void SetEnteredPartyCode(string partyCode);
    public string GetEnteredPartyCode();
}