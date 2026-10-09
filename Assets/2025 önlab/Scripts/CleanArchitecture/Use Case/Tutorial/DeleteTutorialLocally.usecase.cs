using System;
using System.Threading.Tasks;

public class DeleteTutorialLocallyUsecase
{
    public event Action<EventArgs> OnTutorialZipLocallyDeleted;
    private readonly ITutorialService _tutorialService;

    public DeleteTutorialLocallyUsecase(ITutorialService tutorialService)
    {
        _tutorialService = tutorialService;
    }

    public async Task DeleteTutorialLocally(string tutorialId)
    {
        await _tutorialService.DeleteTutorialLocally(tutorialId);
        OnTutorialZipLocallyDeleted?.Invoke(new EventArgs());
    }
    
    public void OnChange(Action<EventArgs> listener)
    {
        OnTutorialZipLocallyDeleted += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnTutorialZipLocallyDeleted -= listener;
    }
}