using System;
using System.Threading.Tasks;
using UnityEngine;

public class UploadTutorialUsecase
{
    public event Action<TutorialUploadedEventArgs> OnTutorialUploaded;
    private readonly ITutorialService _service;
    public UploadTutorialUsecase
    (
        ITutorialService service
    )
    {
        _service = service;
    }

    public async Task UploadTutorial()
    {
        var tutorial = await _service.UploadTutorial();
        OnTutorialUploaded?.Invoke(new TutorialUploadedEventArgs(tutorial));
    }
    
    public void OnChange(Action<TutorialUploadedEventArgs> listener)
    {
        OnTutorialUploaded += listener;
    }

    public void RemoveListener(Action<TutorialUploadedEventArgs> listener)
    {
        OnTutorialUploaded -= listener;
    }
}