using System.Collections.Generic;

public interface IPlayerService
{
    void Login(string name, string password);
    void ChangeName(string newName);
    PlayerDto GetCurrentPlayer();
}