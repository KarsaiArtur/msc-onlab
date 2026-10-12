using System;
using System.Collections.Generic;

public class ChangeObjectsInsideUsecase
{
    public event Action<ObjectsInsideChangedEventArgs> OnObjectsInsideChanged;
    private readonly ITargetAreaService _service;
    public ChangeObjectsInsideUsecase(ITargetAreaService service)
    {
        _service = service;
    }

    public void ChangeObjectsInside(string targetAreaId, int number, string objectTag, string objectId, TutorialObjectDto tutorialObjectData, string taskId)
    {
        var newValue = _service.ChangeObjectsInside(targetAreaId, number, objectTag, objectId, tutorialObjectData, taskId);
        OnObjectsInsideChanged?.Invoke(newValue);
    }

    public void SetObjectsInside(string objectId, HashSet<string> objectsInside)
    {
        _service.SetObjectsInside(objectId, objectsInside);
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