using System;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;

public class ChangeObjectsInsideUsecase
{
    public event Action<ObjectsInsideChangedEventArgs> OnObjectsInsideChanged;
    public event Action<ObjectsInsideChangedEventArgs> OnStartingObjectsInsideChanged;
    private readonly ITargetAreaService _service;
    public ChangeObjectsInsideUsecase(ITargetAreaService service)
    {
        _service = service;
    }

    public void ChangeObjectsInside(string objectId, int number, string objectTag, TutorialObjectDto tutorialObjectData)
    {
        var newValue = _service.ChangeObjectsInside(objectId, number, objectTag, tutorialObjectData);
        OnObjectsInsideChanged?.Invoke(newValue);
    }

    public void SetStartingObjectsInside(string objectId)
    {
        var newValue = _service.SetStartingObjectsInside(objectId);
        OnStartingObjectsInsideChanged?.Invoke(newValue);
    }

    public void SetObjectsInside(string objectId, HashSet<string> objectsInside, bool starting)
    {
        _service.SetObjectsInside(objectId, objectsInside, starting);
    }
    
    public void OnChange(Action<ObjectsInsideChangedEventArgs> listener)
    {
        OnObjectsInsideChanged += listener;
    }

    public void RemoveListener(Action<ObjectsInsideChangedEventArgs> listener)
    {
        OnObjectsInsideChanged -= listener;
    }
    
    public void OnStartingObjectsInsideChange(Action<ObjectsInsideChangedEventArgs> listener)
    {
        OnStartingObjectsInsideChanged += listener;
    }

    public void RemoveStartingObjectsInsideListener(Action<ObjectsInsideChangedEventArgs> listener)
    {
        OnStartingObjectsInsideChanged -= listener;
    }
}