using System;

public class ToggleTargetAreaLockedUsecase
{
    public event Action<LockedChangedEventArgs> OnLockedChanged;
    private readonly ITargetAreaService _service;
    public ToggleTargetAreaLockedUsecase(ITargetAreaService service)
    {
        _service = service;
    }

    public void ToggleLocked(string objectId)
    {
        var newValue = _service.ToggleLocked(objectId);
        OnLockedChanged?.Invoke(newValue);
    }
    

    public void SetLocked(string objectId, bool isLocked)
    {
        var newValue = _service.SetLocked(objectId, isLocked);
        OnLockedChanged?.Invoke(newValue);
    }
    
    public void OnChange(Action<LockedChangedEventArgs> listener)
    {
        OnLockedChanged += listener;
    }

    public void RemoveListener(Action<LockedChangedEventArgs> listener)
    {
        OnLockedChanged -= listener;
    }
}