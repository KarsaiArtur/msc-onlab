using System;

public class SetTutorialTaskDescriptionUsecase
{
    public event Action<TutorialTaskDescriptionChangedEventArgs> OnTutorialTaskDescriptionChanged;
    private readonly ITutorialTaskService _service;
    public SetTutorialTaskDescriptionUsecase(ITutorialTaskService service)
    {
        _service = service;
    }

    public void SetTutorialTaskDescription(string taskId, string description)
    {
        var newValue = _service.SetTutorialTaskDescription(taskId, description);
        OnTutorialTaskDescriptionChanged?.Invoke(newValue);
    }
    
    public void OnChange(Action<TutorialTaskDescriptionChangedEventArgs> listener)
    {
        OnTutorialTaskDescriptionChanged += listener;
    }

    public void RemoveListener(Action<TutorialTaskDescriptionChangedEventArgs> listener)
    {
        OnTutorialTaskDescriptionChanged -= listener;
    }
}