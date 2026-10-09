using System;
using System.Threading.Tasks;

public class ToggleTutorialPublishedUsecase
{
    public event Action<TutorialPublishToggledEventArgs> OnTutorialPublishedToggled;
    private readonly ITutorialService _service;
    public ToggleTutorialPublishedUsecase
    (
        ITutorialService service
    )
    {
        _service = service;
    }

    public async Task ToggleTutorialPublished(string tutorialId)
    {
        var isPublished = await _service.ToggleTutorialPublished(tutorialId);
        OnTutorialPublishedToggled?.Invoke(new TutorialPublishToggledEventArgs(isPublished));
    }
    
    public void OnChange(Action<TutorialPublishToggledEventArgs> listener)
    {
        OnTutorialPublishedToggled += listener;
    }

    public void RemoveListener(Action<TutorialPublishToggledEventArgs> listener)
    {
        OnTutorialPublishedToggled -= listener;
    }
}