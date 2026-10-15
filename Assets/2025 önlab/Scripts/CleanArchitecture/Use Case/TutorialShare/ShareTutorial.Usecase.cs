using System;
using System.Threading.Tasks;

public class ShareTutorialUsecase
{
    public event Action<TutorialSharedEventArgs> OnTutorialShared;

    private readonly ITutorialShareService _service;
    private readonly ITutorialService _tutorialService;

    public ShareTutorialUsecase(ITutorialShareService service, ITutorialService tutorialService)
    {
        _service = service;
        _tutorialService = tutorialService;
    }

    public async Task ShareWith(string userId)
    {
        var tutorialId = _tutorialService.GetTutorial()?.id;
        await _service.ShareWith(tutorialId, userId);

        OnTutorialShared?.Invoke(new TutorialSharedEventArgs(tutorialId, userId));
    }

    public void OnChange(Action<TutorialSharedEventArgs> listener)
    {
        OnTutorialShared += listener;
    }

    public void RemoveListener(Action<TutorialSharedEventArgs> listener)
    {
        OnTutorialShared -= listener;
    }
}