using System;

public class SetStartingObjectsInsideUsecase
{
    private readonly ITutorialTaskService _service;
    public SetStartingObjectsInsideUsecase(ITutorialTaskService service)
    {
        _service = service;
    }

    public void SetStartingObjectsInside(int objectsInside, string taskId)
    {
        _service.SetStartingObjectsInside(objectsInside, taskId);
    }
}