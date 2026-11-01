using System;
using System.Threading.Tasks;

public class UnaddCustomObjectFromLibraryUsecase
{
    public event Action<EventArgs> OnCustomObjectUnadded;

    private readonly ICustomObjectService _service;

    public UnaddCustomObjectFromLibraryUsecase(ICustomObjectService service)
    {
        _service = service;
    }

    public async Task UnaddCustomObjectFromLibrary(string customObjectId)
    {
        await _service.UnaddCustomObjectFromLibrary(customObjectId);

        OnCustomObjectUnadded?.Invoke(EventArgs.Empty);
    }

    public void OnChange(Action<EventArgs> listener)
    {
        OnCustomObjectUnadded += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnCustomObjectUnadded -= listener;
    }
}