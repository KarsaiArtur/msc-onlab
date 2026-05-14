using System;
using System.Threading.Tasks;

public class LogoutUsecase
{
    public event Action<EventArgs> OnUserLoggedout;
    private readonly IPlayerService _service;
    public LogoutUsecase(IPlayerService service)
    {
        _service = service;
    }

    public void Logout()
    {
        _service.Logout();
        OnUserLoggedout?.Invoke(new EventArgs());
    }
    
    public void OnChange(Action<EventArgs> listener)
    {
        OnUserLoggedout += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnUserLoggedout -= listener;
    }
}