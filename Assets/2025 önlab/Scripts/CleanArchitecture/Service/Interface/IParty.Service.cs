using System.Collections.Generic;
using System.Threading.Tasks;

public interface IPartyService
{
    void SetPartyState(string partyLeaderId, string partyCode, string startedTutorialId, bool isEditorMode, bool isPrivateLobby);
    public void SetSearchText(string searchText);
    public void ClearSearchText();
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

    Task<List<PartyInviteDto>> GetPartyInvites();
    Task<List<FriendForInviteDto>> GetFriendsForInvite();

    Task SendPartyInvite(string inviteeId, string partyCode, string tutorialId);
    Task AcceptPartyInvite(string partyInviteId);
    Task RejectPartyInvite(string partyInviteId);

    bool ToggleTutorialMode();
    void SetTutorialMode(bool isEditorMode);
    bool IsEditorMode();
    bool TogglePrivateLobby();
    void SetPrivateLobby(bool isPrivateLobby);
    bool IsPrivateLobby();
}