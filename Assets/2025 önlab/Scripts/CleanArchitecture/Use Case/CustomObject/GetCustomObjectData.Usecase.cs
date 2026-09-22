using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class GetCustomObjectDataUsecase
{
    private readonly ICustomObjectService _service;
    public GetCustomObjectDataUsecase(ICustomObjectService service)
    {
        _service = service;
    }

    public async Task<IHCustomObject> GetCustomObjectData(string customObjectId)
    {
        return await _service.GetCustomObjectData(customObjectId);
    }
}