using System;
using System.Collections.Generic;

public class GetTargetAreaUsecase
{
    private readonly ITargetAreaService _service;
    public GetTargetAreaUsecase(ITargetAreaService service)
    {
        _service = service;
    }

    public List<string> GetTargetAreasByTaskId(string taskId)
    {
        return _service.GetTargetAreasByTaskId(taskId);
    }

    public TargetAreaDto GetTargetAreaById(string id)
    {
        return _service.GetTargetAreaById(id);
    }

    public List<TargetAreaDto> GetEditedTargetAreas()
    {
        return _service.GetEditedTargetAreas();
    }

    public List<TargetAreaDto> GetAllTargetAreas()
    {
        return _service.GetAllTargetAreas();
    }
}