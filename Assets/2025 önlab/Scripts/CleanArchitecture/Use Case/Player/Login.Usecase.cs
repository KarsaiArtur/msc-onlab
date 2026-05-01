using System;

public class LoginUsecase
{
    //public event Action<TargetNumberChangedEventArgs> OnTargetNumberChanged;
    private readonly IPlayerService _service;
    public LoginUsecase(IPlayerService service)
    {
        _service = service;
    }

    public void Login(string name, string password)
    {
        _service.Login(name, password);
        //OnTargetNumberChanged?.Invoke(newValue);
    }
    
    /*public void OnChange(Action<TargetNumberChangedEventArgs> listener)
    {
        OnTargetNumberChanged += listener;
    }

    public void RemoveListener(Action<TargetNumberChangedEventArgs> listener)
    {
        OnTargetNumberChanged -= listener;
    }*/
}