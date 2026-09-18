using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class ListCustomObjectsUsecase
{
    private readonly ICustomObjectService _service;
    public ListCustomObjectsUsecase(ICustomObjectService service)
    {
        _service = service;
    }

    public async Task<List<IHCustomObject>> ListCustomObjects()
    {
        return await _service.ListCustomObjects();
    }
}