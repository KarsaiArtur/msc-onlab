using System;

public class SetTaskIdUsecase
{
    private readonly ITutorialObjectService _service;
    public SetTaskIdUsecase(ITutorialObjectService service)
    {
        _service = service;
    }

    public void SetTaskId(string taskId, string objectId)
    {
        _service.SetTaskId(taskId, objectId);
    }
}