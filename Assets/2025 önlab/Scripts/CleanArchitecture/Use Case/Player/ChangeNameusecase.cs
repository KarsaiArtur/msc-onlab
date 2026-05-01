using System;

public class ChangeNameUsecase
{
    //public event Action<TaskCompletionChangedEventArgs> OnTaskCompletionChanged;
    private readonly IPlayerService _service;
    public ChangeNameUsecase(IPlayerService service)
    {
        _service = service;
    }

    public void ChangeName(string newName)
    {
        _service.ChangeName(newName);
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