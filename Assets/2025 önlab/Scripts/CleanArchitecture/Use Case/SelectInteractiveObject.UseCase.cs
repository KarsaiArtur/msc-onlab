using System;
using UnityEngine;

public class SelectInteractiveObjectUsecase
{
    public event Action<SelectedChangedEventArgs> OnSelectedChanged;
    private readonly IInteractiveObjectService _service;
    public SelectInteractiveObjectUsecase(IInteractiveObjectService service)
    {
        _service = service;
    }

    public void SelectTargetArea(string objectId)
    {
        var newValue = _service.SelectTargetArea(objectId);
        OnSelectedChanged?.Invoke(newValue);
    }

    public void SelectTutorialObject(string objectId)
    {
        var newValue = _service.SelectTutorialObject(objectId);

        OnSelectedChanged?.Invoke(newValue);
    }
    
    public void OnChange(Action<SelectedChangedEventArgs> listener)
    {
        OnSelectedChanged += listener;
    }

    public void RemoveListener(Action<SelectedChangedEventArgs> listener)
    {
        OnSelectedChanged -= listener;
    }
}