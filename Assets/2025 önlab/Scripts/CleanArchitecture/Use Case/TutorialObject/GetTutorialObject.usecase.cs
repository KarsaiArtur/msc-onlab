using System;
using System.Collections.Generic;

public class GetTutorialObjectUsecase
{
    private readonly ITutorialObjectService _service;
    public GetTutorialObjectUsecase(ITutorialObjectService service)
    {
        _service = service;
    }

    public List<TutorialObjectDto> GetAllTutorialObjects()
    {
        return _service.GetAllTutorialObjects();
    }

    public TutorialObjectDto GetTutorialObjectById(string id)
    {
        return _service.GetTutorialObjectById(id);
    }

    public GetSelectedTutorialObjectDto GetSelectedTutorialObject()
    {
        return _service.GetSelectedTutorialObject();
    }

    public List<TutorialObjectDto> GetEditedTutorialObjects()
    {
        return _service.GetEditedTutorialObjects();
    }
}