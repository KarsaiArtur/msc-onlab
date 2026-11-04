using System;

public class ToggleHoldableByUserUsecase
{
    public event Action<HoldableChangedEventArgs> OnHoldableChanged;
    private readonly ITutorialObjectService _service;
    public ToggleHoldableByUserUsecase(ITutorialObjectService service)
    {
        _service = service;
    }

    public void ToggleHoldableByPlayer(string objectId, CoopTaskPlayerType playerType)
    {
        var newValue = _service.ToggleHoldableByPlayer(objectId, playerType);
        OnHoldableChanged?.Invoke(newValue);
    }

    public void SetHoldableByPlayer(string objectId, CoopTaskPlayerType holdableByPlayer)
    {
        var newValue = _service.SetHoldableByPlayer(objectId, holdableByPlayer);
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