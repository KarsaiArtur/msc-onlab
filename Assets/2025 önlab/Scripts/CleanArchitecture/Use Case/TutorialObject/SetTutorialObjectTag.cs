using System;

public class SetTutorialObjectTagUsecase
{
    public event Action<TutorialObjectTagChangedEventArgs> OnTutorialObjectTagChanged;
    private readonly ITutorialObjectService _service;
    public SetTutorialObjectTagUsecase(ITutorialObjectService service)
    {
        _service = service;
    }

    public void SetTutorialObjectTag(string objectId, string tag)
    {
        var newValue = _service.SetTutorialObjectTag(objectId, tag);
        OnTutorialObjectTagChanged?.Invoke(newValue);
    }
    
    public void OnChange(Action<TutorialObjectTagChangedEventArgs> listener)
    {
        OnTutorialObjectTagChanged += listener;
    }

    public void RemoveListener(Action<TutorialObjectTagChangedEventArgs> listener)
    {
        OnTutorialObjectTagChanged -= listener;
    }
}