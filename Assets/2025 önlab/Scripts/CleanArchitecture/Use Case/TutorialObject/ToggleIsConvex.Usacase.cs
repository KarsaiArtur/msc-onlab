using System;

public class ToggleIsConvexUsecase
{
    public event Action<IsConvexChangedEventArgs> OnIsConvexChanged;
    private readonly ITutorialObjectService _service;
    public ToggleIsConvexUsecase(ITutorialObjectService service)
    {
        _service = service;
    }

    public void ToggleIsConvex(string objectId)
    {
        var newValue = _service.ToggleIsConvex(objectId);
        OnIsConvexChanged?.Invoke(newValue);
    }

    public void SetIsConvex(string objectId, bool isConvex)
    {
        var newValue = _service.SetIsConvex(objectId, isConvex);
        OnIsConvexChanged?.Invoke(newValue);
    }

    public void OnChange(Action<IsConvexChangedEventArgs> listener)
    {
        OnIsConvexChanged += listener;
    }

    public void RemoveListener(Action<IsConvexChangedEventArgs> listener)
    {
        OnIsConvexChanged -= listener;
    }
}