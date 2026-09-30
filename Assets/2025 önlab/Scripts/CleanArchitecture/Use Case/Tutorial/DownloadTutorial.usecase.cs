using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class DownloadTutorialUsecase
{
    public event Action<EventArgs> OnTutorialDownloaded;
    private readonly ITutorialService _tutorialService;

    public DownloadTutorialUsecase(ITutorialService tutorialService)
    {
        _tutorialService = tutorialService;
    }

    public async Task DownloadTutorial(string tutorialId)
    {
        await _tutorialService.DownloadTutorialZip(tutorialId);
        OnTutorialDownloaded?.Invoke(new EventArgs());
    }
    
    public void OnChange(Action<EventArgs> listener)
    {
        OnTutorialDownloaded += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnTutorialDownloaded -= listener;
    }
}