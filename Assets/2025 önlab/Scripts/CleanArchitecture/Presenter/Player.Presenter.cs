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
    private GetCurrentPlayerUsecase _getCurrentPlayerUsecase;
    private IsAuthenticatedUsecase _isAuthenticatedUsecase;
    private LogoutUsecase _logoutUsecase;
    private RefreshCurrentPlayerUsecase _refreshCurrentPlayerUsecase;

    public void SetUsecases(
        LoginUsecase loginUsecase,
        GetCurrentPlayerUsecase getCurrentPlayerUsecase,
        IsAuthenticatedUsecase isAuthenticatedUsecase,
        LogoutUsecase logoutUsecase,
        RefreshCurrentPlayerUsecase refreshCurrentPlayerUsecase
    )
    {
        _loginUsecase = loginUsecase;
        _getCurrentPlayerUsecase = getCurrentPlayerUsecase;
        _isAuthenticatedUsecase = isAuthenticatedUsecase;
        _logoutUsecase = logoutUsecase;
        _refreshCurrentPlayerUsecase = refreshCurrentPlayerUsecase;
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

    public PlayerDto GetCurrentPlayer()
    {
        return _getCurrentPlayerUsecase.GetCurrentPlayer();
    }

    public async Task RefreshCurrentPlayer()
    {
        await _refreshCurrentPlayerUsecase.RefreshCurrentPlayer();
    }

    //Add Listeners
    public void AddListenerOnUserLoggedin(Action<UserLoggedinEventArgs> listener)
    {
        _loginUsecase.OnChange(listener);
    }

    public void AddListenerOnUserLoggedout(Action<EventArgs> listener)
    {
        _logoutUsecase.OnChange(listener);
    }

    //Remove Listeners
    public void RemoveListenerOnUserLoggedin(Action<UserLoggedinEventArgs> listener)
    {
        _loginUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnUserLoggedout(Action<EventArgs> listener)
    {
        _logoutUsecase.RemoveListener(listener);
    }
}