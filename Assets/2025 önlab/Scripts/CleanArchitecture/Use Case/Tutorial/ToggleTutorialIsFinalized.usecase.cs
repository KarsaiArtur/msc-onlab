using System;

public class ToggleTutorialIsFinalizedUsecase
{
    public event Action<bool> OnTutorialIsFinalizedToggled;
    private readonly ITutorialService _service;
    public ToggleTutorialIsFinalizedUsecase
    (
        ITutorialService service
    )
    {
        _service = service;
    }

    public async void ToggleTutorialIsFinalized()
    {
        var isFinalized = await _service.ToggleIsFinalized();
        OnTutorialIsFinalizedToggled?.Invoke(isFinalized);
    }

    public void SetTutorialIsFinalized(bool isFinalized)
    {
        _service.SetIsFinalized(isFinalized);
        OnTutorialIsFinalizedToggled?.Invoke(isFinalized);
    }

    public void OnChange(Action<bool> listener)
    {
        OnTutorialIsFinalizedToggled += listener;
    }

    public void RemoveListener(Action<bool> listener)
    {
        OnTutorialIsFinalizedToggled -= listener;
    }
}