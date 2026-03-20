using System;

public class AddTutorialObjectUsecase
{
    private readonly ITutorialObjectService _service;
    public AddTutorialObjectUsecase(ITutorialObjectService service)
    {
        _service = service;
    }

    public void AddTutorialObject(TutorialObjectData data)
    {
        _service.AddTutorialObject(data);
    }
}