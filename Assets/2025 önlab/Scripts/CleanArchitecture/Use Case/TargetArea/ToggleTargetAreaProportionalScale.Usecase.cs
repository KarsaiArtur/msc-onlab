using System;

public class ToggleTargetAreaProportionalScaleUsecase
{
    public event Action<ProportionalScaleChangedEventArgs> OnProportionalScaleChanged;
    private readonly ITargetAreaService _service;
    public ToggleTargetAreaProportionalScaleUsecase(ITargetAreaService service)
    {
        _service = service;
    }

    public void ToggleProportionalScale(string objectId)
    {
        var newValue = _service.ToggleProportionalScale(objectId);
        OnProportionalScaleChanged?.Invoke(newValue);
    }

    public void SetProportionalScale(string objectId, bool proportionalScale)
    {
        var newValue = _service.SetProportionalScale(objectId, proportionalScale);
        OnProportionalScaleChanged?.Invoke(newValue);
    }

    public bool GetProportionalScale(string objectId)
    {
        return _service.GetProportionalScale(objectId);
    }

    public void OnChange(Action<ProportionalScaleChangedEventArgs> listener)
    {
        OnProportionalScaleChanged += listener;
    }

    public void RemoveListener(Action<ProportionalScaleChangedEventArgs> listener)
    {
        OnProportionalScaleChanged -= listener;
    }
}