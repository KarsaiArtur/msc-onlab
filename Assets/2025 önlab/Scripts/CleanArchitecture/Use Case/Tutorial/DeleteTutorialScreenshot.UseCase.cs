using System;
using System.Threading.Tasks;
using UnityEngine;

public class DeleteTutorialScreenshotUsecase
{
    public event Action<EventArgs> OnTutorialScreenshotDeleted;
    private readonly ITutorialService _tutorialService;

    public DeleteTutorialScreenshotUsecase(ITutorialService tutorialService)
    {
        _tutorialService = tutorialService;
    }

    public void DeleteTutorialScreenshot()
    {
        _tutorialService.DeleteTutorialScreenshot();
        OnTutorialScreenshotDeleted?.Invoke(EventArgs.Empty);
    }

    public void OnChange(Action<EventArgs> listener)
    {
        OnTutorialScreenshotDeleted += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnTutorialScreenshotDeleted -= listener;
    }
}