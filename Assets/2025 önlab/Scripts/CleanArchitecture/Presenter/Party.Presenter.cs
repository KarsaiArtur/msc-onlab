using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class PartyPresenter : MonoBehaviour
{
    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    private CreateNewPartyUsecase _createNewPartyUsecase;
    private RemovePlayerUsecase _removePlayerUsecase;
    private AddPlayerUsecase _addPlayerUsecase;
    private GetPartyDataUsecase _getPartyDataUsecase;
    private SetRoleUsecase _setRoleUsecase;
    private SetPlayerTypeUsecase _setPlayerTypeUsecase;
    private GetPartyInviteDataUsecase _getPartyInviteDataUsecase;
    private SetPartyInviteSearchTextUsecase _setPartyInviteSearchTextUsecase;
    private SendPartyInviteUsecase _sendPartyInviteUsecase;
    private AcceptPartyInviteUsecase _acceptPartyInviteUsecase;
    private RejectPartyInviteUsecase _rejectPartyInviteUsecase;
    private ToggleTutorialModeUsecase _toggleTutorialModeUsecase;
    private TogglePrivateLobbyUsecase _togglePrivateLobbyUsecase;
    private SetPartyStateUsecase _setPartyStateUsecase;

    public void SetUsecases(
        CreateNewPartyUsecase createNewPartyUsecase,
        RemovePlayerUsecase removePlayerUsecase,
        AddPlayerUsecase addPlayerUsecase,
        GetPartyDataUsecase getPartyDataUsecase,
        SetRoleUsecase setRoleUsecase,
        SetPlayerTypeUsecase setPlayerTypeUsecase,
        GetPartyInviteDataUsecase getPartyInviteDataUsecase,
        SetPartyInviteSearchTextUsecase setPartyInviteSearchTextUsecase,
        SendPartyInviteUsecase sendPartyInviteUsecase,
        AcceptPartyInviteUsecase acceptPartyInviteUsecase,
        RejectPartyInviteUsecase rejectPartyInviteUsecase,
        ToggleTutorialModeUsecase toggleTutorialModeUsecase,
        TogglePrivateLobbyUsecase togglePrivateLobbyUsecase,
        SetPartyStateUsecase setPartyStateUsecase
    )
    {
        _createNewPartyUsecase = createNewPartyUsecase;
        _removePlayerUsecase = removePlayerUsecase;
        _addPlayerUsecase = addPlayerUsecase;
        _getPartyDataUsecase = getPartyDataUsecase;
        _setRoleUsecase = setRoleUsecase;
        _setPlayerTypeUsecase = setPlayerTypeUsecase;
        _toggleTutorialModeUsecase = toggleTutorialModeUsecase;
        _togglePrivateLobbyUsecase = togglePrivateLobbyUsecase;
        _getPartyInviteDataUsecase = getPartyInviteDataUsecase;
        _setPartyInviteSearchTextUsecase = setPartyInviteSearchTextUsecase;
        _sendPartyInviteUsecase = sendPartyInviteUsecase;
        _acceptPartyInviteUsecase = acceptPartyInviteUsecase;
        _rejectPartyInviteUsecase = rejectPartyInviteUsecase;
        _setPartyStateUsecase = setPartyStateUsecase;
    }

    public void CreateNewParty()
    {
        _createNewPartyUsecase.CreateNewParty();
    }

    public void AddCurrentPlayer()
    {
        _addPlayerUsecase.AddCurrentPlayer();
    }

    public void AddPlayer(PartyMemberDto playerData)
    {
        _addPlayerUsecase.AddPlayer(playerData);
    }

    public void RemovePlayer(string playerId)
    {
        _removePlayerUsecase.RemovePlayer(playerId);
    }

    public List<PartyMemberDto> GetPartyMembers()
    {
        return _getPartyDataUsecase.GetPartyMembers();
    }

    public bool IsPartyLeader()
    {
        return _getPartyDataUsecase.IsPartyLeader();
    }

    public bool IsPartyActive()
    {
        return _getPartyDataUsecase.IsPartyActive();
    }

    public string GetPartyLeader()
    {
        return _getPartyDataUsecase.GetPartyLeader();
    }

    public void SetPartyLeader(string playerId)
    {
        _getPartyDataUsecase.SetPartyLeader(playerId);
    }

    public void LeaveParty()
    {
        _removePlayerUsecase.LeaveParty();
    }

    public void DisbandParty()
    {
        _removePlayerUsecase.DisbandParty();
    }

    public void SetRole(string playerId, PartyRole role)
    {
        _setRoleUsecase.SetRole(playerId, role);
    }

    public void SetPlayerType(string playerId, CoopTaskPlayerType playerType)
    {
        _setPlayerTypeUsecase.SetPlayerType(playerId, playerType);
    }

    public string GetPartyCode()
    {
        return _getPartyDataUsecase.GetPartyCode();
    }

    public string GetStartedTutorialId()
    {
        return _getPartyDataUsecase.GetStartedTutorialId();
    }

    public void SetEnteredPartyCode(string partyCode)
    {
        _getPartyDataUsecase.SetEnteredPartyCode(partyCode);
    }

    public string GetEnteredPartyCode()
    {
        return _getPartyDataUsecase.GetEnteredPartyCode();
    }

    public async Task<List<PartyInviteDto>> GetPartyInvites()
    {
        return await _getPartyInviteDataUsecase.GetPartyInvites();
    }

    public async Task<List<FriendForInviteDto>> GetFriendsForInvite()
    {
        return await _getPartyInviteDataUsecase.GetFriendsForInvite();
    }

    public void SetSearchText(string searchText)
    {
        _setPartyInviteSearchTextUsecase.SetSearchText(searchText);
    }

    public void ClearSearchText()
    {
        _setPartyInviteSearchTextUsecase.ClearSearchText();
    }

    public async Task SendPartyInvite(string inviteeId)
    {
        await _sendPartyInviteUsecase.SendPartyInvite(
            inviteeId,
            GetPartyCode(),
            GetStartedTutorialId()
        );
    }

    public async Task AcceptPartyInvite(string partyInviteId)
    {
        await _acceptPartyInviteUsecase.AcceptPartyInvite(partyInviteId);
    }

    public async Task RejectPartyInvite(string partyInviteId)
    {
        await _rejectPartyInviteUsecase.RejectPartyInvite(partyInviteId);
    }

    public bool ToggleTutorialMode()
    {
        return _toggleTutorialModeUsecase.ToggleTutorialMode();
    }

    public void SetTutorialMode(bool isEditorMode)
    {
        _toggleTutorialModeUsecase.SetTutorialMode(isEditorMode);
    }

    public bool IsEditorMode()
    {
        return _toggleTutorialModeUsecase.IsEditorMode();
    }

    public bool TogglePrivateLobby()
    {
        return _togglePrivateLobbyUsecase.TogglePrivateLobby();
    }

    public void SetPrivateLobby(bool isPrivateLobby)
    {
        _togglePrivateLobbyUsecase.SetPrivateLobby(isPrivateLobby);
    }

    public bool IsPrivateLobby()
    {
        return _togglePrivateLobbyUsecase.IsPrivateLobby();
    }

    public void SetPartyState(string partyLeaderId, string partyCode, string startedTutorialId, bool isEditorMode, bool isPrivateLobby)
    {
        _setPartyStateUsecase.SetPartyState(partyLeaderId, partyCode, startedTutorialId, isEditorMode, isPrivateLobby);
    }

    //Add Listeners
    public void AddListenerOnPartyMemberAdded(Action<EventArgs> listener)
    {
        _addPlayerUsecase.OnChange(listener);
    }

    public void AddListenerOnRoleChanged(Action<PartyMemberRoleChangedEventArgs> listener)
    {
        _setRoleUsecase.OnChange(listener);
    }

    public void AddListenerOnPartyCreated(Action<EventArgs> listener)
    {
        _createNewPartyUsecase.OnChange(listener);
    }

    public void AddListenerOnPartyMemberRemoved(Action<EventArgs> listener)
    {
        _removePlayerUsecase.OnChange(listener);
    }

    public void AddListenerOnPartyMemberRoleChanged(Action<PartyMemberRoleChangedEventArgs> listener)
    {
        _setRoleUsecase.OnChange(listener);
    }

    public void AddListenerOnPartyInviteSent(Action<PartyInviteSentEventArgs> listener)
    {
        _sendPartyInviteUsecase.OnChange(listener);
    }

    public void AddListenerOnPartyInviteAccepted(Action<PartyInviteAcceptedEventArgs> listener)
    {
        _acceptPartyInviteUsecase.OnChange(listener);
    }

    public void AddListenerOnPartyInviteRejected(Action<PartyInviteRejectedEventArgs> listener)
    {
        _rejectPartyInviteUsecase.OnChange(listener);
    }

    public void AddListenerOnSearchTextChanged(Action<EventArgs> listener)
    {
        _setPartyInviteSearchTextUsecase.OnChange(listener);
    }

    public void AddListenerOnSearchTextCleared(Action<EventArgs> listener)
    {
        _setPartyInviteSearchTextUsecase.OnClear(listener);
    }

    public void AddListenerOnTutorialModeToggled(Action<TutorialModeToggledEventArgs> listener)
    {
        _toggleTutorialModeUsecase.OnChange(listener);
    }

    public void AddListenerOnPrivateLobbyToggled(Action<PrivateLobbyToggledEventArgs> listener)
    {
        _togglePrivateLobbyUsecase.OnChange(listener);
    }

    public void AddListenerOnPartyMemberPlayerTypeChanged(Action<EventArgs> listener)
    {
        _setPlayerTypeUsecase.OnChange(listener);
    }

    public void AddListenerOnPartyStateChanged(Action<EventArgs> listener)
    {
        _setPartyStateUsecase.OnChange(listener);
    }

    //Remove Listeners
    public void RemoveListenerOnPartyMemberAdded(Action<EventArgs> listener)
    {
        _addPlayerUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnRoleChanged(Action<PartyMemberRoleChangedEventArgs> listener)
    {
        _setRoleUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnPartyCreated(Action<EventArgs> listener)
    {
        _createNewPartyUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnPartyMemberRemoved(Action<EventArgs> listener)
    {
        _removePlayerUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnPartyMemberRoleChanged(Action<PartyMemberRoleChangedEventArgs> listener)
    {
        _setRoleUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnPartyInviteSent(Action<PartyInviteSentEventArgs> listener)
    {
        _sendPartyInviteUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnPartyInviteAccepted(Action<PartyInviteAcceptedEventArgs> listener)
    {
        _acceptPartyInviteUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnPartyInviteRejected(Action<PartyInviteRejectedEventArgs> listener)
    {
        _rejectPartyInviteUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnSearchTextChanged(Action<EventArgs> listener)
    {
        _setPartyInviteSearchTextUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnSearchTextCleared(Action<EventArgs> listener)
    {
        _setPartyInviteSearchTextUsecase.RemoveClearListener(listener);
    }

    public void RemoveListenerOnTutorialModeToggled(Action<TutorialModeToggledEventArgs> listener)
    {
        _toggleTutorialModeUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnPrivateLobbyToggled(Action<PrivateLobbyToggledEventArgs> listener)
    {
        _togglePrivateLobbyUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnPartyMemberPlayerTypeChanged(Action<EventArgs> listener)
    {
        _setPlayerTypeUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnPartyStateChanged(Action<EventArgs> listener)
    {
        _setPartyStateUsecase.RemoveListener(listener);
    }
}