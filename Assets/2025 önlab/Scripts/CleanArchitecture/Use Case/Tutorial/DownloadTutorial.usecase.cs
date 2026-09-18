using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class DownloadTutorialUsecase
{
    public event Action<TutorialDownloadedEventArgs> OnTutorialDownloaded;
    private readonly ITutorialService _tutorialService;

    public DownloadTutorialUsecase(ITutorialService tutorialService)
    {
        _tutorialService = tutorialService;
    }

    public async Task DownloadTutorial(string tutorialId)
    {
        var tutorialData = await _tutorialService.DownloadTutorialZip(tutorialId);
        OnTutorialDownloaded?.Invoke(new TutorialDownloadedEventArgs(tutorialData, tutorialId));
    }
    
    public void OnChange(Action<TutorialDownloadedEventArgs> listener)
    {
        OnTutorialDownloaded += listener;
    }

    public void RemoveListener(Action<TutorialDownloadedEventArgs> listener)
    {
        OnTutorialDownloaded -= listener;
    }
}