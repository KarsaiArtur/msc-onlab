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

    public void SetUsecases(
        CreateNewPartyUsecase createNewPartyUsecase,
        RemovePlayerUsecase removePlayerUsecase,
        AddPlayerUsecase addPlayerUsecase,
        GetPartyDataUsecase getPartyDataUsecase
    )
    {
        _createNewPartyUsecase = createNewPartyUsecase;
        _removePlayerUsecase = removePlayerUsecase;
        _addPlayerUsecase = addPlayerUsecase;
        _getPartyDataUsecase = getPartyDataUsecase;
    }

    public void CreateNewParty()
    {
        _createNewPartyUsecase.CreateNewParty();
    }

    public void AddCurrentPlayer()
    {
        _addPlayerUsecase.AddPlayer();
    }

    public void RemovePlayer(string playerId)
    {
        _removePlayerUsecase.RemovePlayer(playerId);
    }

    public List<PlayerDto> GetPartyMembers()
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

    //Add Listeners
    /*public void AddListenerOnSelectedChanged(Action<SelectedChangedEventArgs> listener)
    {
        _selectInteractiveObjectUsecase.OnChange(listener);
    }*

    //Remove Listeners
    /*public void RemoveListenerOnSelectedChanged(Action<SelectedChangedEventArgs> listener)
    {
        _selectInteractiveObjectUsecase.RemoveListener(listener);
    }*/
}