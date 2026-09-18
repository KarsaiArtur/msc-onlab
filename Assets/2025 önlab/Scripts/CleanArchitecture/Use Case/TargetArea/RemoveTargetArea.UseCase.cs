using System;

public class RemoveTargetAreaUsecase
{
    public event Action<TargetAreaDeletedEventArgs> OnDeletedChanged;
    private readonly ITargetAreaService _service;
    public RemoveTargetAreaUsecase(ITargetAreaService service)
    {
        _service = service;
    }

    public void RemoveTargetArea(string id)
    {
        _service.RemoveTargetArea(id);
        OnDeletedChanged?.Invoke(new TargetAreaDeletedEventArgs(id));
    }

    public void RemoveTargetAreasByTaskId(string taskId)
    {
        var targetAreaIds = _service.GetTargetAreasByTaskId(taskId);
        foreach (var id in targetAreaIds)
        {
            _service.RemoveTargetArea(id);
            OnDeletedChanged?.Invoke(new TargetAreaDeletedEventArgs(id));
        }
    }

    public void ClearTargetAreas()
    {
        _service.ClearTargetAreas();
        OnDeletedChanged?.Invoke(new TargetAreaDeletedEventArgs(null));
    }
    
    public void OnChange(Action<TargetAreaDeletedEventArgs> listener)
    {
        OnDeletedChanged += listener;
    }

    public void RemoveListener(Action<TargetAreaDeletedEventArgs> listener)
    {
        OnDeletedChanged -= listener;
    }
}