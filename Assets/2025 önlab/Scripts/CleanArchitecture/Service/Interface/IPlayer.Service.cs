using System.Collections.Generic;
using System.Threading.Tasks;

public interface IPlayerService
{
    Task<string> Login(string name, string password);
    Task<bool> AutoLogin();
    void Logout();
    bool IsAuthenticated();
    void ChangeName(string newName);
    PlayerDto GetCurrentPlayer();
    Task RefreshCurrentPlayer();
}