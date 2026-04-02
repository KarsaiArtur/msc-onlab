using System;

public class SetTutorialTaskTagUsecase
{
    public event Action<TutorialTaskTagChangedEventArgs> OnTutorialTaskTagChanged;
    private readonly ITutorialTaskService _service;
    public SetTutorialTaskTagUsecase(ITutorialTaskService service)
    {
        _service = service;
    }

    public void SetTutorialTaskTag(string taskId, string tagName)
    {
        var newValue = _service.SetTutorialTaskTag(taskId, tagName);
        OnTutorialTaskTagChanged?.Invoke(newValue);
    }
    
    public void OnChange(Action<TutorialTaskTagChangedEventArgs> listener)
    {
        OnTutorialTaskTagChanged += listener;
    }

    public void RemoveListener(Action<TutorialTaskTagChangedEventArgs> listener)
    {
        OnTutorialTaskTagChanged -= listener;
    }
}