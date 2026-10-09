using System;
using System.Threading.Tasks;
using UnityEngine;

public class AddTutorialToLibraryUsecase
{
    public event Action<EventArgs> OnTutorialAddedToLibrary;
    private readonly ITutorialService _service;
    public AddTutorialToLibraryUsecase
    (
        ITutorialService service
    )
    {
        _service = service;
    }

    public async Task AddTutorialToLibrary(string tutorialId)
    {
        await _service.AddTutorialToLibrary(tutorialId);
        OnTutorialAddedToLibrary?.Invoke(new EventArgs());
    }
    
    public void OnChange(Action<EventArgs> listener)
    {
        OnTutorialAddedToLibrary += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnTutorialAddedToLibrary -= listener;
    }
}