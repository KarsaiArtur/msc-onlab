using System;

public class SetTutorialUsecase
{
    private readonly ITutorialService _service;
    public event Action<TutorialSetEventArgs> OnTutorialSet;
    public event Action<TutorialPreviewImageSetEventArgs> OnTutorialPreviewImageSet;
    public SetTutorialUsecase(ITutorialService service)
    {
        _service = service;
    }

    public void SetTutorial(TutorialDto tutorial)
    {
        _service.SetTutorial(tutorial);
    }

    public void SetPreviewImage(byte[] imageBytes)
    {
        _service.SetPreviewImage(imageBytes);
        OnTutorialPreviewImageSet?.Invoke(new TutorialPreviewImageSetEventArgs(imageBytes));
    }

    public void SetTutorialAndNotify(TutorialDto tutorial)
    {
        _service.SetTutorial(tutorial);
        OnTutorialSet?.Invoke(new TutorialSetEventArgs(null));
    }

    public void OnChange(Action<TutorialSetEventArgs> listener)
    {
        OnTutorialSet += listener;
    }

    public void OnPreviewImageSet(Action<TutorialPreviewImageSetEventArgs> listener)
    {
        OnTutorialPreviewImageSet += listener;
    }

    public void RemoveListener(Action<TutorialSetEventArgs> listener)
    {
        OnTutorialSet -= listener;
    }

    public void RemovePreviewImageSetListener(Action<TutorialPreviewImageSetEventArgs> listener)
    {
        OnTutorialPreviewImageSet -= listener;
    }
}