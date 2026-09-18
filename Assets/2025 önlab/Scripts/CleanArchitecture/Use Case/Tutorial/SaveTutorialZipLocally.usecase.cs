using System;

public class SaveTutorialZipLocallyUsecase
{
    public event Action<EventArgs> OnTutorialZipLocallySaved;
    private readonly ITutorialService _tutorialService;

    public SaveTutorialZipLocallyUsecase(ITutorialService tutorialService)
    {
        _tutorialService = tutorialService;
    }

    public void SaveTutorialZipLocally(byte[] tutorialData, string tutorialId)
    {
        _tutorialService.SaveTutorialZipLocally(tutorialData, tutorialId);
        OnTutorialZipLocallySaved?.Invoke(new EventArgs());
    }
    
    public void OnChange(Action<EventArgs> listener)
    {
        OnTutorialZipLocallySaved += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnTutorialZipLocallySaved -= listener;
    }
}