using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPresenter : MonoBehaviour
{
    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    private LoginUsecase _loginUsecase;
    private ChangeNameUsecase _changeNameUsecase;
    private GetCurrentPlayerUsecase _getCurrentPlayerUsecase;

    public void SetUsecases(
        LoginUsecase loginUsecase,
        ChangeNameUsecase changeNameUsecase,
        GetCurrentPlayerUsecase getCurrentPlayerUsecase
    )
    {
        _loginUsecase = loginUsecase;
        _changeNameUsecase = changeNameUsecase;
        _getCurrentPlayerUsecase = getCurrentPlayerUsecase;
    }

    public void Login(string name, string password)
    {
        _loginUsecase.Login(name, password);
    }

    public void ChangeName(string newName)
    {
        _changeNameUsecase.ChangeName(newName);
    }

    public PlayerDto GetCurrentPlayer()
    {
        return _getCurrentPlayerUsecase.GetCurrentPlayer();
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