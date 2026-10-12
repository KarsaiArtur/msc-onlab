using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public class CustomObjectService : ICustomObjectService
{
    private readonly IHttpClientService _httpService;

    public CustomObjectService(IHttpClientService httpService)
    {
        _httpService = httpService;
    }

    public Task EditCustomObjectScale(string customObjectId, Vector3Data scale) => _httpService.EditScale(customObjectId, scale);

    public Task<List<IHCustomObject>> ListCustomObjects() => _httpService.ListCustomObjects();

    public Task<Sprite> LoadCustomObjectPreview(string customObjectId) => _httpService.LoadCustomObjectPreview(customObjectId);

    public Task<IHCustomObject> GetCustomObjectData(string customObjectId) => _httpService.GetCustomObjectData(customObjectId);

    public Task<byte[]> LoadGlb(string customObjectId) => _httpService.LoadGlb(customObjectId);
}