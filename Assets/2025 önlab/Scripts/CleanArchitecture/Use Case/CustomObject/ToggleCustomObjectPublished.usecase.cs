using System;
using System.Threading.Tasks;

public class ToggleCustomObjectPublishedUsecase
{
    public event Action<CustomObjectPublishedToggledEventArgs> OnCustomObjectPublishedToggled;

    private readonly ICustomObjectService _service;

    public ToggleCustomObjectPublishedUsecase(ICustomObjectService service)
    {
        _service = service;
    }

    public async Task<bool> ToggleCustomObjectPublished(string customObjectId)
    {
        var isPublished = await _service.ToggleCustomObjectPublished(customObjectId);

        OnCustomObjectPublishedToggled?.Invoke(new CustomObjectPublishedToggledEventArgs(isPublished));

        return isPublished;
    }

    public void OnChange(Action<CustomObjectPublishedToggledEventArgs> listener)
    {
        OnCustomObjectPublishedToggled += listener;
    }

    public void RemoveListener(Action<CustomObjectPublishedToggledEventArgs> listener)
    {
        OnCustomObjectPublishedToggled -= listener;
    }
}