using System;

public class ToggleGravityUsecase
{
    public event Action<GravityChangedEventArgs> OnGravityChanged;
    private readonly ITutorialObjectService _service;
    public ToggleGravityUsecase(ITutorialObjectService service)
    {
        _service = service;
    }

    public void ToggleGravity(string objectId)
    {
        var newValue = _service.ToggleGravity(objectId);
        OnGravityChanged?.Invoke(newValue);
    }
    
    public void SetGravity(string objectId, bool useGravity)
    {
        var newValue = _service.SetGravity(objectId, useGravity);
        OnGravityChanged?.Invoke(newValue);
    }
    
    public void OnChange(Action<GravityChangedEventArgs> listener)
    {
        OnGravityChanged += listener;
    }

    public void RemoveListener(Action<GravityChangedEventArgs> listener)
    {
        OnGravityChanged -= listener;
    }
}