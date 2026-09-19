using System;

public class TutorialModeUsecase
{
    public event Action<TutorialModeChangedEventArgs> OnTutorialModeChanged;
    private readonly ITutorialService _service;
    public TutorialModeUsecase(ITutorialService service)
    {
        _service = service;
    }

    public void SetTutorialMode(TutorialMode mode)
    {
        _service.SetMode(mode);
        OnTutorialModeChanged?.Invoke(new TutorialModeChangedEventArgs(mode));
    }

    public TutorialMode GetTutorialMode()
    {
        return _service.GetMode();
    }

    public void OnChange(Action<TutorialModeChangedEventArgs> listener)
    {
        OnTutorialModeChanged += listener;
    }

    public void RemoveListener(Action<TutorialModeChangedEventArgs> listener)
    {
        OnTutorialModeChanged -= listener;
    }
}