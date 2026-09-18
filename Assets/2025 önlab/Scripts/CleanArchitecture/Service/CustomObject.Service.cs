using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class CustomObjectService : ICustomObjectService
{
    private readonly IHttpClientService _httpService;

    public CustomObjectService(IHttpClientService httpService)
    {
        _httpService = httpService;
    }

    public Task EditCustomObjectScale(string customObjectId, Scale scale) => _httpService.EditScale(customObjectId, scale);

    public Task<List<IHCustomObject>> ListCustomObjects() => _httpService.ListCustomObjects();

    public Task<byte[]> LoadGlb(string customObjectId) => _httpService.LoadGlb(customObjectId);
}