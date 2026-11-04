using System;
using System.Threading.Tasks;

public class ShareCustomObjectUsecase
{
    public event Action<CustomObjectSharedEventArgs> OnCustomObjectShared;

    private readonly ICustomObjectShareService _service;
    private readonly ICustomObjectService _customObjectService;

    public ShareCustomObjectUsecase(ICustomObjectShareService service, ICustomObjectService customObjectService)
    {
        _service = service;
        _customObjectService = customObjectService;
    }

    public async Task ShareWith(string userId)
    {
        var customObjectId = _customObjectService.GetCustomObject()?._id;
        await _service.ShareWith(customObjectId, userId);

        OnCustomObjectShared?.Invoke(new CustomObjectSharedEventArgs(customObjectId, userId));
    }

    public void OnChange(Action<CustomObjectSharedEventArgs> listener)
    {
        OnCustomObjectShared += listener;
    }

    public void RemoveListener(Action<CustomObjectSharedEventArgs> listener)
    {
        OnCustomObjectShared -= listener;
    }
}