using System;
using System.Threading.Tasks;

public class AddCustomObjectToLibraryUsecase
{
    public event Action<EventArgs> OnCustomObjectAdded;

    private readonly ICustomObjectService _service;

    public AddCustomObjectToLibraryUsecase(ICustomObjectService service)
    {
        _service = service;
    }

    public async Task AddCustomObjectToLibrary(string customObjectId)
    {
        await _service.AddCustomObjectToLibrary(customObjectId);

        OnCustomObjectAdded?.Invoke(EventArgs.Empty);
    }

    public void OnChange(Action<EventArgs> listener)
    {
        OnCustomObjectAdded += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnCustomObjectAdded -= listener;
    }
}