using UnityEngine;

public class PlayerService : IPlayerService
{
    PlayerDto currentPlayer;

    public void Login(string name, string password)
    {
        var id = MongoIdGenerator.Generate();
        currentPlayer = new PlayerDto(id, name);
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