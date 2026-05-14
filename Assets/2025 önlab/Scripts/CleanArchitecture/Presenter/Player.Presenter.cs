using System;
using System.Collections.Generic;
using System.Threading.Tasks;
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
    private IsAuthenticatedUsecase _isAuthenticatedUsecase;
    private LogoutUsecase _logoutUsecase;

    public void SetUsecases(
        LoginUsecase loginUsecase,
        ChangeNameUsecase changeNameUsecase,
        GetCurrentPlayerUsecase getCurrentPlayerUsecase,
        IsAuthenticatedUsecase isAuthenticatedUsecase,
        LogoutUsecase logoutUsecase
    )
    {
        _loginUsecase = loginUsecase;
        _changeNameUsecase = changeNameUsecase;
        _getCurrentPlayerUsecase = getCurrentPlayerUsecase;
        _isAuthenticatedUsecase = isAuthenticatedUsecase;
        _logoutUsecase = logoutUsecase;
    }

    public async Task Init()
    {
        await AutoLogin();
    }

    public async Task Login(string name, string password)
    {
        await _loginUsecase.Login(name, password);
    }

    public async Task AutoLogin()
    {
        await _loginUsecase.AutoLogin();
    }

    public void Logout()
    {
        _logoutUsecase.Logout();
    }

    public bool IsAuthenticated()
    {
        return _isAuthenticatedUsecase.IsAuthenticated();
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
    public void AddListenerOnUserLoggedin(Action<UserLoggedinEventArgs> listener)
    {
        _loginUsecase.OnChange(listener);
    }

    //Remove Listeners
    public void RemoveListenerOnUserLoggedin(Action<UserLoggedinEventArgs> listener)
    {
        _loginUsecase.RemoveListener(listener);
    }
}