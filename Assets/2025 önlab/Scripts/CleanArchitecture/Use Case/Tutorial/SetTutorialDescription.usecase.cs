using System;

public class SetTutorialDescriptionUsecase
{
    public event Action<string> OnTutorialDescriptionChanged;
    private readonly ITutorialService _service;
    public SetTutorialDescriptionUsecase(ITutorialService service)
    {
        _service = service;
    }

    public void SetTutorialDescription(string description)
    {
        var newValue = _service.SetTutorialDescription(description);
        OnTutorialDescriptionChanged?.Invoke(newValue);
    }

    public void OnChange(Action<string> listener)
    {
        OnTutorialDescriptionChanged += listener;
    }

    public void RemoveListener(Action<string> listener)
    {
        OnTutorialDescriptionChanged -= listener;
    }
}