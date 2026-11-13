using System;

public class ToggleTutorialModeUsecase
{
    public event Action<TutorialModeToggledEventArgs> OnEditorModeToggled;

    private readonly IPartyService _partyService;

    public ToggleTutorialModeUsecase(IPartyService partyService)
    {
        _partyService = partyService;
    }

    public bool ToggleTutorialMode()
    {
        bool isEditorMode = _partyService.ToggleTutorialMode();

        OnEditorModeToggled?.Invoke(
            new TutorialModeToggledEventArgs(isEditorMode)
        );

        return isEditorMode;
    }

    public void SetTutorialMode(bool isEditorMode)
    {
        if (_partyService.IsEditorMode() == isEditorMode)
            return;

        _partyService.SetTutorialMode(isEditorMode);

        OnEditorModeToggled?.Invoke(
            new TutorialModeToggledEventArgs(isEditorMode)
        );
    }

    public bool IsEditorMode()
    {
        return _partyService.IsEditorMode();
    }

    public void OnChange(Action<TutorialModeToggledEventArgs> listener)
    {
        OnEditorModeToggled += listener;
    }

    public void RemoveListener(Action<TutorialModeToggledEventArgs> listener)
    {
        OnEditorModeToggled -= listener;
    }
}