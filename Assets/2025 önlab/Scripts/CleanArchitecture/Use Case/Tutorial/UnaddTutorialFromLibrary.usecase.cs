using System;
using System.Threading.Tasks;
using UnityEngine;

public class UnaddTutorialFromLibraryUsecase
{
    public event Action<EventArgs> OnTutorialUnaddedFromLibrary;
    private readonly ITutorialService _service;
    public UnaddTutorialFromLibraryUsecase
    (
        ITutorialService service
    )
    {
        _service = service;
    }

    public async Task UnaddTutorialFromLibrary(string tutorialId)
    {
        await _service.UnaddTutorialFromLibrary(tutorialId);
        OnTutorialUnaddedFromLibrary?.Invoke(new EventArgs());
    }
    
    public void OnChange(Action<EventArgs> listener)
    {
        OnTutorialUnaddedFromLibrary += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnTutorialUnaddedFromLibrary -= listener;
    }
}