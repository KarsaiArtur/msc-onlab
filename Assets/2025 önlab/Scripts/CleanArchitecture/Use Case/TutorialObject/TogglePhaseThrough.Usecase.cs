using System;

public class TogglePhaseThroughUsecase
{
    public event Action<PhaseThroughChangedEventArgs> OnPhaseTroughChanged;
    private readonly ITutorialObjectService _service;
    public TogglePhaseThroughUsecase(ITutorialObjectService service)
    {
        _service = service;
    }

    public void TogglePhaseThrough()
    {
        var newValue = _service.TogglePhaseThrough();
        OnPhaseTroughChanged?.Invoke(newValue);
    }
    
    public void OnChange(Action<PhaseThroughChangedEventArgs> listener)
    {
        OnPhaseTroughChanged += listener;
    }

    public void RemoveListener(Action<PhaseThroughChangedEventArgs> listener)
    {
        OnPhaseTroughChanged -= listener;
    }
}