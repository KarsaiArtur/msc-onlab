using System.Threading.Tasks;

public class GetCustomObjectByIdUsecase
{
    private readonly ICustomObjectService _service;

    public GetCustomObjectByIdUsecase(ICustomObjectService service)
    {
        _service = service;
    }

    public Task<CustomObjectListItemDto> GetCustomObjectById(string customObjectId)
    {
        return _service.GetCustomObjectById(customObjectId);
    }
}