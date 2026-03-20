using System;
using UnityEngine;

public class TargetAreaPresenter : MonoBehaviour
{
    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    private SelectInteractiveObjectUsecase _selectInteractiveObjectUsecase;
    private AddTargetAreaUsecase _addTargetAreaUsecase;
    private RemoveTargetAreaUsecase _removeTargetAreaUsecase;
    private ToggleTargetAreaLockedUsecase _toggleTargetAreaLockedUsecase;

    public void SetUsecases(SelectInteractiveObjectUsecase selectInteractiveObjectUsecase, AddTargetAreaUsecase addTargetAreaUsecase, RemoveTargetAreaUsecase removeTargetAreaUseCase, ToggleTargetAreaLockedUsecase toggleTargetAreaLockedUsecase)
    {
        _selectInteractiveObjectUsecase = selectInteractiveObjectUsecase;
        _addTargetAreaUsecase = addTargetAreaUsecase;
        _removeTargetAreaUsecase = removeTargetAreaUseCase;
        _toggleTargetAreaLockedUsecase = toggleTargetAreaLockedUsecase;
    }

    public void SelectTargetArea(string objectId)
    {
        _selectInteractiveObjectUsecase.SelectTargetArea(objectId);
    }

    public void AddTargetArea(TargetAreaData targetArea)
    {
        _addTargetAreaUsecase.AddTargetArea(targetArea);
    }

    public void ToggleTargetAreaLocked()
    {
        _toggleTargetAreaLockedUsecase.ToggleLocked();
    }

    public void RemoveTargetArea(string objectId)
    {
        _removeTargetAreaUsecase.RemoveTargetArea(objectId);
    }

    public void RemoveTargetAreasByTaskId(string taskId)
    {
        _removeTargetAreaUsecase.RemoveTargetAreasByTaskId(taskId);
    }

    //Add Listeners
    public void AddListenerOnSelectedChanged(Action<SelectedChangedEventArgs> listener)
    {
        _selectInteractiveObjectUsecase.OnChange(listener);
    }

    public void AddListenerOnLockedChanged(Action<LockedChangedEventArgs> listener)
    {
        _toggleTargetAreaLockedUsecase.OnChange(listener);
    }

    public void AddListenerOnDeleted(Action<TargetAreaDeletedEventArgs> listener)
    {
        _removeTargetAreaUsecase.OnChange(listener);
    }

    //Remove Listeners
    public void RemoveListenerOnSelectedChanged(Action<SelectedChangedEventArgs> listener)
    {
        _selectInteractiveObjectUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnLockedChanged(Action<LockedChangedEventArgs> listener)
    {
        _toggleTargetAreaLockedUsecase.RemoveListener(listener);
    }
    
    public void RemoveListenerOnDeleted(Action<TargetAreaDeletedEventArgs> listener)
    {
        _removeTargetAreaUsecase.RemoveListener(listener);
    }
}