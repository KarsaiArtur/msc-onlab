using System;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

public class CheckTaskCompletionUsecase
{
    public event Action<TaskCompletionChangedEventArgs> OnTaskCompletionChanged;
    private readonly ITutorialTaskService _service;
    public CheckTaskCompletionUsecase(ITutorialTaskService service)
    {
        _service = service;
    }

    public void CheckTaskCompletion(int objectsInside)
    {
        var newValue = _service.CheckTaskCompletion(objectsInside);
        OnTaskCompletionChanged?.Invoke(newValue);
    }

    public void SetTaskCompletion(bool isCompleted, bool isChanged)
    {
        var newValue = _service.SetTaskCompletion(isCompleted, isChanged);
        OnTaskCompletionChanged?.Invoke(newValue);
    }

    public void OnChange(Action<TaskCompletionChangedEventArgs> listener)
    {
        OnTaskCompletionChanged += listener;
    }

    public void RemoveListener(Action<TaskCompletionChangedEventArgs> listener)
    {
        OnTaskCompletionChanged -= listener;
    }
}