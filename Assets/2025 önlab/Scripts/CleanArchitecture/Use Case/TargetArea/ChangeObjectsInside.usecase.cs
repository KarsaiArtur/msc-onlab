using System;

public class ChangeObjectsInsideUsecase
{
    public event Action<ObjectsInsideChangedEventArgs> OnObjectsInsideChanged;
    private readonly ITargetAreaService _service;
    public ChangeObjectsInsideUsecase(ITargetAreaService service)
    {
        _service = service;
    }

    public void ChangeObjectsInside(string objectId, int number, string objectTag, TutorialObjectDto tutorialObjectData)
    {
        var newValue = _service.ChangeObjectsInside(objectId, number, objectTag, tutorialObjectData);
        if (newValue.activeChanged)
        {  
            OnObjectsInsideChanged?.Invoke(newValue);
        }
    }

    public void SetStartingObjectsInside(string objectId)
    {
        _service.SetStartingObjectsInside(objectId);
    }
    
    public void OnChange(Action<ObjectsInsideChangedEventArgs> listener)
    {
        OnObjectsInsideChanged += listener;
    }

    public void RemoveListener(Action<ObjectsInsideChangedEventArgs> listener)
    {
        OnObjectsInsideChanged -= listener;
    }
}