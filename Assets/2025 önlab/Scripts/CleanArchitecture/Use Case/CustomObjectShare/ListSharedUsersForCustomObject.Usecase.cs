using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class ListSharedUsersForCustomObjectUsecase
{
    private readonly ICustomObjectShareService _service;

    public ListSharedUsersForCustomObjectUsecase(ICustomObjectShareService service)
    {
        _service = service;
    }

    public async Task<List<CustomObjectSharedUserDto>> Load(string customObjectId)
    {
        return await _service.ListSharedUsersForCustomObject(customObjectId);
    }

    public List<CustomObjectSharedUserDto> GetSharedUsers()
    {
        return _service.GetSharedUsers();
    }
}