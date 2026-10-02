using System;

public class SetTutorialObjectNameUsecase
{
    public event Action<TutorialObjectNameChangedEventArgs> OnTutorialObjectNameChanged;
    private readonly ITutorialObjectService _service;
    public SetTutorialObjectNameUsecase(ITutorialObjectService service)
    {
        _service = service;
    }

    public void SetTutorialObjectName(string objectId, string name)
    {
        var newValue = _service.SetTutorialObjectName(objectId, name);
        OnTutorialObjectNameChanged?.Invoke(newValue);
    }
    
    public void OnChange(Action<TutorialObjectNameChangedEventArgs> listener)
    {
        OnTutorialObjectNameChanged += listener;
    }

    public void RemoveListener(Action<TutorialObjectNameChangedEventArgs> listener)
    {
        OnTutorialObjectNameChanged -= listener;
    }
}