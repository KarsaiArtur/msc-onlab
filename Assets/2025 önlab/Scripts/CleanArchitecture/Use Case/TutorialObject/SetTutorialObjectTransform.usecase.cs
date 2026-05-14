using System;
using UnityEngine;

public class SetTutorialObjectTransformUsecase
{
    public event Action<TransformChangedEventArgs> OnTransformChanged;
    private readonly ITutorialObjectService _service;
    public SetTutorialObjectTransformUsecase(ITutorialObjectService service)
    {
        _service = service;
    }

    public void SetTutorialObjectTransform(string objectId, Vector3 position, Vector3 rotation, Vector3 scale, Vector3 childScale)
    {
        var newValue = _service.SetTutorialObjectTransform(objectId, position, rotation, scale, childScale);
        OnTransformChanged?.Invoke(newValue);
    }

    public void OnChange(Action<TransformChangedEventArgs> listener)
    {
        OnTransformChanged += listener;
    }

    public void RemoveListener(Action<TransformChangedEventArgs> listener)
    {
        OnTransformChanged -= listener;
    }
}