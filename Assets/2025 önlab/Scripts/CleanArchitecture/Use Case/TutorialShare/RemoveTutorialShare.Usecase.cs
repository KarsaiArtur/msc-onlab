using System;
using System.Threading.Tasks;

public class RemoveTutorialShareUsecase
{
    public event Action<TutorialShareRemovedEventArgs> OnShareRemoved;

    private readonly ITutorialShareService _service;

    private readonly ITutorialService _tutorialService;

    public RemoveTutorialShareUsecase(ITutorialShareService service, ITutorialService tutorialService)
    {
        _service = service;
        _tutorialService = tutorialService;
    }

    public async Task RemoveShare(string userId)
    {
        var tutorialId = _tutorialService.GetTutorial()?.id;
        await _service.RemoveShare(tutorialId, userId);

        OnShareRemoved?.Invoke(new TutorialShareRemovedEventArgs(tutorialId, userId));
    }

    public void OnChange(Action<TutorialShareRemovedEventArgs> listener)
    {
        OnShareRemoved += listener;
    }

    public void RemoveListener(Action<TutorialShareRemovedEventArgs> listener)
    {
        OnShareRemoved -= listener;
    }
}