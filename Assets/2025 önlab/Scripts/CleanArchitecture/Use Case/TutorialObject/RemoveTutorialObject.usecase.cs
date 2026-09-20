using System;

public class RemoveTutorialObjectUsecase
{
    public event Action<TutorialObjectDeletedEventArgs> OnDeletedChanged;
    private readonly ITutorialObjectService _service;
    public RemoveTutorialObjectUsecase(ITutorialObjectService service)
    {
        _service = service;
    }

    public void RemoveTutorialObject(string id)
    {
        var tutorialObject = _service.RemoveTutorialObject(id);
        OnDeletedChanged?.Invoke(new TutorialObjectDeletedEventArgs(id, tutorialObject.taskId));
    }

    public void ClearTutorialObjects()
    {
        _service.ClearTutorialObjects();
        OnDeletedChanged?.Invoke(new TutorialObjectDeletedEventArgs(null, null));
    }
    
    public void OnChange(Action<TutorialObjectDeletedEventArgs> listener)
    {
        OnDeletedChanged += listener;
    }

    public void RemoveListener(Action<TutorialObjectDeletedEventArgs> listener)
    {
        OnDeletedChanged -= listener;
    }
}