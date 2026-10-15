using System;
using System.Threading.Tasks;
using UnityEngine;

public class ToggleTutorialAccessLevelUsecase
{
    public event Action<TutorialAccessLevelChangedEventArgs> OnAccessLevelChanged;
    private readonly ITutorialShareService _service;
    private readonly ITutorialService _tutorialService;

    public ToggleTutorialAccessLevelUsecase(ITutorialShareService service, ITutorialService tutorialService)
    {
        _service = service;
        _tutorialService = tutorialService;
    }

    public async Task ToggleAccessLevel(string userId)
    {
        var tutorialId = _tutorialService.GetTutorial()?.id;
        var accessLevel = await _service.ToggleAccessLevel(tutorialId, userId);

        OnAccessLevelChanged?.Invoke(new TutorialAccessLevelChangedEventArgs(tutorialId, userId, accessLevel));
    }

    public void OnChange(Action<TutorialAccessLevelChangedEventArgs> listener)
    {
        OnAccessLevelChanged += listener;
    }

    public void RemoveListener(Action<TutorialAccessLevelChangedEventArgs> listener)
    {
        OnAccessLevelChanged -= listener;
    }
}