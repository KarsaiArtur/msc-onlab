using System;
using System.Collections.Generic;

public class AddTutorialObjectUsecase
{
    public event Action<EventArgs> OnAdded;
    private readonly ITutorialObjectService _service;
    public AddTutorialObjectUsecase(ITutorialObjectService service)
    {
        _service = service;
    }

    public void AddTutorialObject(TutorialObjectDto data)
    {
        _service.AddTutorialObject(data);
        OnAdded?.Invoke(new EventArgs());
    }

    public void AddTutorialObjects(List<TutorialObjectDto> data)
    {
        _service.AddTutorialObjects(data);
        OnAdded?.Invoke(new EventArgs());
    }
    
    public void OnChange(Action<EventArgs> listener)
    {
        OnAdded += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnAdded -= listener;
    }
}