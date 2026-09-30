using System;
using UnityEngine;

public class UploadTutorialUsecase
{
    public event Action<EventArgs> OnTutorialUploaded;
    private readonly ITutorialService _service;
    public UploadTutorialUsecase
    (
        ITutorialService service
    )
    {
        _service = service;
    }

    public void UploadTutorial()
    {
        _service.UploadTutorial();
        OnTutorialUploaded?.Invoke(new EventArgs());
    }
    
    public void OnChange(Action<EventArgs> listener)
    {
        OnTutorialUploaded += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnTutorialUploaded -= listener;
    }
}