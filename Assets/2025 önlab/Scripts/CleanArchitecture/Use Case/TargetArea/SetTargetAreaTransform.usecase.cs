using System;
using UnityEngine;

public class SetTargetAreaTransformUsecase
{
    private readonly ITargetAreaService _service;
    public SetTargetAreaTransformUsecase(ITargetAreaService service)
    {
        _service = service;
    }

    public void SetTargetAreaTransform(string objectId, Vector3 position, Vector3 rotation, Vector3 scale)
    {
        _service.SetTargetAreaTransform(objectId, position, rotation, scale);
    }
}