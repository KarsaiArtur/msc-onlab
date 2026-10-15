using System;

public class ToggleTutorialIsCoopUsecase
{
    public event Action<bool> OnTutorialIsCoopToggled;
    private readonly ITutorialService _service;
    public ToggleTutorialIsCoopUsecase
    (
        ITutorialService service
    )
    {
        _service = service;
    }

    public void ToggleTutorialIsCoop()
    {
        var isCoop = _service.ToggleIsCoop();
        OnTutorialIsCoopToggled?.Invoke(isCoop);
    }

    public void SetTutorialIsCoop(bool isCoop)
    {
        _service.SetIsCoop(isCoop);
        OnTutorialIsCoopToggled?.Invoke(isCoop);
    }

    public void OnChange(Action<bool> listener)
    {
        OnTutorialIsCoopToggled += listener;
    }

    public void RemoveListener(Action<bool> listener)
    {
        OnTutorialIsCoopToggled -= listener;
    }
}