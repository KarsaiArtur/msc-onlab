using System;
using System.Threading.Tasks;
using UnityEngine;

public class TakeTutorialScreenshotUseCase
{
    public event Action<TutorialScreenshotTakenEventArgs> OnTutorialScreenshotTaken;
    public event Action<EventArgs> OnTutorialTakeScreenshotRequested;
    private readonly IScreenshotService _screenshotService;
    private readonly ITutorialService _tutorialService;

    public TakeTutorialScreenshotUseCase(IScreenshotService screenshotService, ITutorialService tutorialService)
    {
        _screenshotService = screenshotService;
        _tutorialService = tutorialService;
    }

    public async Task TakeTutorialScreenshot(Camera camera)
    {
        OnTutorialTakeScreenshotRequested?.Invoke(EventArgs.Empty);
        var screenshot = await _screenshotService.Capture(camera);

        if (screenshot == null)
            return;

        _tutorialService.SetPreviewImage(screenshot);

        OnTutorialScreenshotTaken?.Invoke(new TutorialScreenshotTakenEventArgs(screenshot));
    }
    
    public void ApplySynchronizedScreenshot(byte[] screenshot)
    {
        if (screenshot == null || screenshot.Length == 0)
            return;

        _tutorialService.SetPreviewImage(screenshot);

        OnTutorialScreenshotTaken?.Invoke(new TutorialScreenshotTakenEventArgs(screenshot));
    }

    public void OnChange(Action<TutorialScreenshotTakenEventArgs> listener)
    {
        OnTutorialScreenshotTaken += listener;
    }

    public void RemoveListener(Action<TutorialScreenshotTakenEventArgs> listener)
    {
        OnTutorialScreenshotTaken -= listener;
    }

    public void OnTutorialTakeScreenshotRequestedChanged(Action<EventArgs> listener)
    {
        OnTutorialTakeScreenshotRequested += listener;
    }

    public void RemoveTutorialTakeScreenshotRequestedListener(Action<EventArgs> listener)
    {
        OnTutorialTakeScreenshotRequested -= listener;
    }
}