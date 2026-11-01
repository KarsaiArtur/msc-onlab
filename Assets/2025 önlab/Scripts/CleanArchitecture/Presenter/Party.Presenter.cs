using System;
using System.Collections.Generic;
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

    public void SetUsecases(
        CreateNewPartyUsecase createNewPartyUsecase,
        RemovePlayerUsecase removePlayerUsecase,
        AddPlayerUsecase addPlayerUsecase,
        GetPartyDataUsecase getPartyDataUsecase,
        SetRoleUsecase setRoleUsecase,
        SetPlayerTypeUsecase setPlayerTypeUsecase
    )
    {
        _createNewPartyUsecase = createNewPartyUsecase;
        _removePlayerUsecase = removePlayerUsecase;
        _addPlayerUsecase = addPlayerUsecase;
        _getPartyDataUsecase = getPartyDataUsecase;
        _setRoleUsecase = setRoleUsecase;
        _setPlayerTypeUsecase = setPlayerTypeUsecase;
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
}