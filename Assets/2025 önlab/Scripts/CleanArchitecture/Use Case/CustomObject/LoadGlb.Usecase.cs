using System.Threading.Tasks;

public class LoadGlbUseCase
{
    private readonly ICustomObjectService _service;
    public LoadGlbUseCase(ICustomObjectService service)
    {
        _service = service;
    }

    public async Task<byte[]> ListCustomObjects(string customObjectId)
    {
        return await _service.LoadGlb(customObjectId);
    }
}