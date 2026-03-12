using System;

public class ToggleGravityUsecase
{
    public EventHandler<GravityChangedEventArgs> OnGravityChanged;
    private readonly IGravityService _service;
    public ToggleGravityUsecase(IGravityService service)
    {
        _service = service;
    }

    public void ToggleGravity(string objectId)
    {
        var newValue = _service.ToggleGravity(objectId);
        OnGravityChanged?.Invoke(this, newValue);
    }

    public void SetGravity(bool useGravity)
    {
        _service.SetGravity(useGravity);
    }

    public void OnChange(Action<GravityChangedEventArgs> listener)
    {
        OnGravityChanged += (sender, args) =>
        {
            listener(args);
        };
    }
}