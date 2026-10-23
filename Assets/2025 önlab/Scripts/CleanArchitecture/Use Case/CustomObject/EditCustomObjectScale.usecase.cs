using System;
using System.Threading.Tasks;

public class EditCustomObjectScaleUsecase
{
    public event Action<EventArgs> OnCustomObjectScaleEdited;
    private readonly ICustomObjectService _service;
    public EditCustomObjectScaleUsecase(ICustomObjectService service)
    {
        _service = service;
    }

    public async Task EditCustomObjectScale(string customObjectId, Vector3Data scale)
    {
        await _service.EditCustomObjectScale(customObjectId, scale);
        OnCustomObjectScaleEdited?.Invoke(new EventArgs());
    }
    
    public void OnChange(Action<EventArgs> listener)
    {
        OnCustomObjectScaleEdited += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnCustomObjectScaleEdited -= listener;
    }
}