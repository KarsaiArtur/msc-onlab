using System.Collections.Generic;
using System.Threading.Tasks;

public class CustomObjectListService : ICustomObjectListService
{
    private readonly IHttpClientService _httpService;

    public CustomObjectListService(IHttpClientService httpService)
    {
        _httpService = httpService;
    }

    public Task<List<CustomObjectListItemDto>> ListCustomObjects()
    {
        return _httpService.ListCustomObjects();
    }

    public Task<List<CustomObjectListItemDto>> ListCustomObjectsForUser()
    {
        return _httpService.ListCustomObjectsForUser();
    }

    public Task<List<CustomObjectListItemDto>> ListAddedCustomObjectsForUser()
    {
        return _httpService.ListAddedCustomObjectsForUser();
    }

    public Task<List<CustomObjectListItemDto>> ListCustomObjectsForEditor()
    {
        return _httpService.ListCustomObjectsForEditor();
    }
}