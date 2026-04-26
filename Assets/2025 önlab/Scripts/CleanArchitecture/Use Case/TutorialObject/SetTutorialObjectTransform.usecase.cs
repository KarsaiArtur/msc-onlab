using System;
using UnityEngine;

public class SetTutorialObjectTransformUsecase
{
    private readonly ITutorialObjectService _service;
    public SetTutorialObjectTransformUsecase(ITutorialObjectService service)
    {
        _service = service;
    }

    public void SetTutorialObjectTransform(string objectId, Vector3 position, Vector3 rotation, Vector3 scale)
    {
        _service.SetTutorialObjectTransform(objectId, position, rotation, scale);
    }
}