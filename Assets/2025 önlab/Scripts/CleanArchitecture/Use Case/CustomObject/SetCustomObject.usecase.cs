using System;

public class SetCustomObjectUsecase
{
    public event Action<CustomObjectSetEventArgs> OnCustomObjectSet;

    private readonly ICustomObjectService _service;

    public SetCustomObjectUsecase(ICustomObjectService service)
    {
        _service = service;
    }

    public void SetCustomObject(CustomObjectListItemDto customObject)
    {
        _service.SetCustomObject(customObject);

        OnCustomObjectSet?.Invoke(new CustomObjectSetEventArgs(customObject));
    }

    public void OnChange(Action<CustomObjectSetEventArgs> listener)
    {
        OnCustomObjectSet += listener;
    }

    public void RemoveListener(Action<CustomObjectSetEventArgs> listener)
    {
        OnCustomObjectSet -= listener;
    }
}