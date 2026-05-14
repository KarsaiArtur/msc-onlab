using System;
using System.Threading.Tasks;

public class LoginUsecase
{
    public event Action<UserLoggedinEventArgs> OnUserLoggedin;
    private readonly IPlayerService _service;
    public LoginUsecase(IPlayerService service)
    {
        _service = service;
    }

    public async Task Login(string name, string password)
    {
        var errorMessage = await _service.Login(name, password);
        OnUserLoggedin?.Invoke(new UserLoggedinEventArgs(string.IsNullOrEmpty(errorMessage), errorMessage));
    }

    public async Task AutoLogin()
    {
        var success = await _service.AutoLogin();
        OnUserLoggedin?.Invoke(new UserLoggedinEventArgs(success, ""));
    }
    
    public void OnChange(Action<UserLoggedinEventArgs> listener)
    {
        OnUserLoggedin += listener;
    }

    public void RemoveListener(Action<UserLoggedinEventArgs> listener)
    {
        OnUserLoggedin -= listener;
    }
}