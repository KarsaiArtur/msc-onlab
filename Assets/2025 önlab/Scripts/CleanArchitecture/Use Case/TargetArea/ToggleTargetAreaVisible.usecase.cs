using System;

public class ToggleTargetAreaVisibleUsecase
{
    public event Action<VisibleChangedEventArgs> OnVisibleChanged;
    private readonly ITargetAreaService _service;
    public ToggleTargetAreaVisibleUsecase(ITargetAreaService service)
    {
        _service = service;
    }

    public void ToggleVisible(string objectId)
    {
        var newValue = _service.ToggleVisible(objectId);
        OnVisibleChanged?.Invoke(newValue);
    }

    public void SetVisible(string objectId, bool isVisible)
    {
        var newValue = _service.SetVisible(objectId, isVisible);
        OnVisibleChanged?.Invoke(newValue);
    }

    public void OnChange(Action<VisibleChangedEventArgs> listener)
    {
        OnVisibleChanged += listener;
    }

    public void RemoveListener(Action<VisibleChangedEventArgs> listener)
    {
        OnVisibleChanged -= listener;
    }
}