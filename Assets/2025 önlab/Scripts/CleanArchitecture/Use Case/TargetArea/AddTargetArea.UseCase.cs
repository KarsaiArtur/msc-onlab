using System;

public class AddTargetAreaUsecase
{
    private readonly ITargetAreaService _service;
    public AddTargetAreaUsecase(ITargetAreaService service)
    {
        _service = service;
    }

    public void AddTargetArea(TargetAreaDto data)
    {
        _service.AddTargetArea(data);
    }
}