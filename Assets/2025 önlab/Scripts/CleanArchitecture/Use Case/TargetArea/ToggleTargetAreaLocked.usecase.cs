using System;

public class ToggleTargetAreaLockedUsecase
{
    public event Action<LockedChangedEventArgs> OnLockedChanged;
    private readonly ITargetAreaService _service;
    public ToggleTargetAreaLockedUsecase(ITargetAreaService service)
    {
        _service = service;
    }

    public void ToggleLocked()
    {
        var newValue = _service.ToggleLocked();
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