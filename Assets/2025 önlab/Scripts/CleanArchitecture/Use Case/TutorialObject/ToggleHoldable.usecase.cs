using System;

public class ToggleHoldableByUserUsecase
{
    public event Action<HoldableChangedEventArgs> OnHoldableChanged;
    private readonly ITutorialObjectService _service;
    public ToggleHoldableByUserUsecase(ITutorialObjectService service)
    {
        _service = service;
    }

    public void ToggleHoldableByPlayer()
    {
        var newValue = _service.ToggleHoldableByPlayer();
        OnHoldableChanged?.Invoke(newValue);
    }
    
    public void OnChange(Action<HoldableChangedEventArgs> listener)
    {
        OnHoldableChanged += listener;
    }

    public void RemoveListener(Action<HoldableChangedEventArgs> listener)
    {
        OnHoldableChanged -= listener;
    }
}