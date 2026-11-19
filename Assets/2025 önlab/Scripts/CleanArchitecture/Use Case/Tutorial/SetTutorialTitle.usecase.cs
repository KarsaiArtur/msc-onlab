using System;

public class SetTutorialTitleUsecase
{
    public event Action<string> OnTutorialTitleChanged;
    private readonly ITutorialService _service;
    public SetTutorialTitleUsecase(ITutorialService service)
    {
        _service = service;
    }

    public void SetTutorialTitle(string title)
    {
        var newValue = _service.SetTutorialTitle(title);
        OnTutorialTitleChanged?.Invoke(newValue);
    }

    public void OnChange(Action<string> listener)
    {
        OnTutorialTitleChanged += listener;
    }

    public void RemoveListener(Action<string> listener)
    {
        OnTutorialTitleChanged -= listener;
    }
}