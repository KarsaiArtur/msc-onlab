using System;

public class ToggleCollisionDetectModeUsecase
{
    public event Action<CollisionDetectModeChangedEventArgs> OnCollisionDetectModeChanged;
    private readonly ITutorialTaskService _service;
    public ToggleCollisionDetectModeUsecase(ITutorialTaskService service)
    {
        _service = service;
    }

    public void ToggleCollisionDetectMode(string taskId)
    {
        var newValue = _service.ToggleCollisionDetectMode(taskId);
        OnCollisionDetectModeChanged?.Invoke(newValue);
    }

    public void SetCollisionDetectMode(string taskId, CollisionDetectMode collisionDetectMode)
    {
        var newValue = _service.SetCollisionDetectMode(taskId, collisionDetectMode);
        OnCollisionDetectModeChanged?.Invoke(newValue);
    }

    public void OnChange(Action<CollisionDetectModeChangedEventArgs> listener)
    {
        OnCollisionDetectModeChanged += listener;
    }

    public void RemoveListener(Action<CollisionDetectModeChangedEventArgs> listener)
    {
        OnCollisionDetectModeChanged -= listener;
    }
}