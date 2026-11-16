using System;

public class TogglePingModeUsecase
{
    public event Action<bool> OnPingModeToggled;
    private readonly ITutorialService _service;
    public TogglePingModeUsecase
    (
        ITutorialService service
    )
    {
        _service = service;
    }

    public void TogglePingMode()
    {
        var pingModeActive = _service.TogglePingModeActive();
        OnPingModeToggled?.Invoke(pingModeActive);
    }

    public bool IsPingModeActive()
    {
        return _service.IsPingModeActive();
    }

    public void OnChange(Action<bool> listener)
    {
        OnPingModeToggled += listener;
    }

    public void RemoveListener(Action<bool> listener)
    {
        OnPingModeToggled -= listener;
    }
}