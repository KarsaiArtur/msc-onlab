using System;
using UnityEngine;

public class SetTargetAreaTransformUsecase
{
    public event Action<TransformChangedEventArgs> OnTransformChanged;
    private readonly ITargetAreaService _service;
    public SetTargetAreaTransformUsecase(ITargetAreaService service)
    {
        _service = service;
    }

    public void SetTargetAreaTransform(string objectId, Vector3 position, Vector3 rotation, Vector3 scale, Vector3 childScale)
    {
        var newValue = _service.SetTargetAreaTransform(objectId, position, rotation, scale, childScale);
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