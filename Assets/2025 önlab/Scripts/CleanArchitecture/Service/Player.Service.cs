using System.Threading.Tasks;
using Mirror;
using UnityEngine;

public class PlayerService : IPlayerService
{
    private readonly IHttpClientService httpService;
    private readonly IAuthTokenProvider tokenProvider;
    PlayerDto currentPlayer;

    public PlayerService(IHttpClientService httpService, IAuthTokenProvider tokenProvider)
    {
        this.httpService = httpService;
        this.tokenProvider = tokenProvider;
    }

    public async Task<string> Login(string name, string password)
    {
        var token = await httpService.Login(name, password);

        if (string.IsNullOrEmpty(token))
            return "Login failed. Please check your credentials and try again.";

        tokenProvider.SetToken(token);

        var loggedInUser = await httpService.GetLoggedInUser();

        currentPlayer = new PlayerDto(loggedInUser._id, loggedInUser.userName, loggedInUser.primaryColor, loggedInUser.secondaryColor, loggedInUser.avatarIcon);
        return null;
    }

    public async Task RefreshCurrentPlayer()
    {
        if (string.IsNullOrEmpty(tokenProvider.GetToken()))
        {
            Debug.LogWarning("No user is currently logged in.");
            return;
        }

        var loggedInUser = await httpService.GetLoggedInUser();

        currentPlayer = new PlayerDto(loggedInUser._id, loggedInUser.userName, loggedInUser.primaryColor, loggedInUser.secondaryColor, loggedInUser.avatarIcon);
    }


    public async Task<bool> AutoLogin()
    {
        if (string.IsNullOrEmpty(tokenProvider.GetToken()))
            return false;

        try
        {
            var loggedInUser = await httpService.GetLoggedInUser();

            currentPlayer = new PlayerDto(loggedInUser._id, loggedInUser.userName, loggedInUser.primaryColor, loggedInUser.secondaryColor, loggedInUser.avatarIcon);
            return true;
        }
        catch
        {
            tokenProvider.ClearToken();
            return false;
        }
    }

    public void Logout()
    {
        if (string.IsNullOrEmpty(tokenProvider.GetToken()))
        {
            Debug.LogWarning("No user is currently logged in.");
            return;
        }

        tokenProvider.ClearToken();
        currentPlayer = null;
    }

    public bool IsAuthenticated() => !string.IsNullOrEmpty(tokenProvider.GetToken()) && currentPlayer != null;

    public void ChangeName(string newName)
    {
        if (currentPlayer == null)
        {
            Debug.LogError("No player is currently logged in.");
            return;
        }

        currentPlayer.name = newName;
    }

    public PlayerDto GetCurrentPlayer() => currentPlayer;
}