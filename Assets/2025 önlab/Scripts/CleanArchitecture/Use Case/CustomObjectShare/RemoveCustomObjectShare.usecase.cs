using System;
using System.Threading.Tasks;

public class RemoveCustomObjectShareUsecase
{
    public event Action<CustomObjectShareRemovedEventArgs> OnShareRemoved;

    private readonly ICustomObjectShareService _service;

    private readonly ICustomObjectService _customObjectService;

    public RemoveCustomObjectShareUsecase(ICustomObjectShareService service, ICustomObjectService customObjectService)
    {
        _service = service;
        _customObjectService = customObjectService;
    }

    public async Task RemoveShare(string userId)
    {
        var customObjectId = _customObjectService.GetCustomObject()?._id;
        await _service.RemoveShare(customObjectId, userId);

        OnShareRemoved?.Invoke(new CustomObjectShareRemovedEventArgs(customObjectId, userId));
    }

    public void OnChange(Action<CustomObjectShareRemovedEventArgs> listener)
    {
        OnShareRemoved += listener;
    }

    public void RemoveListener(Action<CustomObjectShareRemovedEventArgs> listener)
    {
        OnShareRemoved -= listener;
    }
}