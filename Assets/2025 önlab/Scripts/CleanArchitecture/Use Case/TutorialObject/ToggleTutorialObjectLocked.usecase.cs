using System;

public class ToggleTutorialObjectLockedUsecase
{
    public event Action<LockedChangedEventArgs> OnLockedChanged;
    private readonly ITutorialObjectService _service;
    public ToggleTutorialObjectLockedUsecase(ITutorialObjectService service)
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