using System.Threading.Tasks;
using Mirror;
using UnityEngine;

public class PlayerService : IPlayerService
{
    PlayerDto currentPlayer;
    string authenticationToken;

    public async Task<string> Login(string name, string password)
    {
        authenticationToken = await HttpService.Login(name, password);
        if (string.IsNullOrEmpty(authenticationToken))
        {
            return "Login failed. Please check your credentials and try again.";
        }

        var loggedInUser = await HttpService.GetLoggedInUser(authenticationToken);
        PlayerPrefs.SetString("authenticationToken", authenticationToken);
        
        currentPlayer = new PlayerDto(loggedInUser._id, loggedInUser.userName);
        return null;
    }

    public async Task<bool> AutoLogin()
    {
        var savedToken = PlayerPrefs.GetString("authenticationToken", null);
        if (string.IsNullOrEmpty(savedToken))
        {
            return false;
        }

        authenticationToken = savedToken;
        var loggedInUser = await HttpService.GetLoggedInUser(authenticationToken);
        if (loggedInUser == null)
        {
            PlayerPrefs.DeleteKey("authenticationToken");
            return false;
        }

        currentPlayer = new PlayerDto(loggedInUser._id, loggedInUser.userName);
        return true;
    }

    public void Logout()
    {
        if (string.IsNullOrEmpty(authenticationToken))
        {
            Debug.LogWarning("No user is currently logged in.");
            return;
        }

        authenticationToken = null;
        currentPlayer = null;
        PlayerPrefs.DeleteKey("authenticationToken");
    }
    
    public bool IsAuthenticated()
    {
        return !string.IsNullOrEmpty(authenticationToken);
    }

    public void ChangeName(string newName)
    {
        if (currentPlayer == null)
        {
            Debug.LogError("No player is currently logged in.");
            return;
        }

        currentPlayer.name = newName;
    }

    public PlayerDto GetCurrentPlayer()
    {
        return currentPlayer;
    }
}