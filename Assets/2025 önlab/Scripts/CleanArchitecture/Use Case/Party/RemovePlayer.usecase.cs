using System;

public class RemovePlayerUsecase
{
    //public event Action<TaskCompletionChangedEventArgs> OnTaskCompletionChanged;
    private readonly IPartyService _service;
    public RemovePlayerUsecase(IPartyService service)
    {
        _service = service;
    }

    public void RemovePlayer(string playerId)
    {
        _service.RemovePlayer(playerId);
        //OnTaskCompletionChanged?.Invoke(newValue);
    }

    /*public void OnChange(Action<TaskCompletionChangedEventArgs> listener)
    {
        OnTaskCompletionChanged += listener;
    }

    public void RemoveListener(Action<TaskCompletionChangedEventArgs> listener)
    {
        OnTaskCompletionChanged -= listener;
    }*/
}