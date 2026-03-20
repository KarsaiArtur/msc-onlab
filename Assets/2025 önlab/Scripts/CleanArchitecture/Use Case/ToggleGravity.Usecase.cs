using System;

public class ToggleGravityUsecase
{
    public event Action<GravityChangedEventArgs> OnGravityChanged;
    private readonly ITutorialObjectService _service;
    public ToggleGravityUsecase(ITutorialObjectService service)
    {
        _service = service;
    }

    public void ToggleGravity()
    {
        var newValue = _service.ToggleGravity();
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