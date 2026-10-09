using System;

public class SetTutorialUsecase
{
    private readonly ITutorialService _service;
    public event Action<TutorialSetEventArgs> OnTutorialSet;
    public SetTutorialUsecase(ITutorialService service)
    {
        _service = service;
    }

    public void SetTutorial(TutorialDto tutorial)
    {
        _service.SetTutorial(tutorial);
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

    public void RemoveListener(Action<TutorialSetEventArgs> listener)
    {
        OnTutorialSet -= listener;
    }
}