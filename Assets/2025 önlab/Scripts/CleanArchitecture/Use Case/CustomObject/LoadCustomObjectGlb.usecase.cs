using System.Threading.Tasks;

public class LoadCustomObjectGlbUsecase
{
    private readonly ICustomObjectService _service;

    public LoadCustomObjectGlbUsecase(ICustomObjectService service)
    {
        _service = service;
    }

    public Task<byte[]> LoadCustomObjectGlb(string customObjectId)
    {
        return _service.LoadCustomObjectGlb(customObjectId);
    }
}