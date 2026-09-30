using System;
using System.Collections.Generic;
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
    private ToggleTargetAreaVisibleUsecase _toggleTargetAreaVisibleUsecase;
    private ToggleTargetAreaUsecase _toggleTargetAreaUsecase;
    private GetTargetAreaUsecase _getTargetAreaUsecase;
    private ChangeObjectsInsideUsecase _changeObjectsInsideUsecase;
    private SetTargetAreaTransformUsecase _setTargetAreaTransformUsecase;
    private SetActiveTargetAreasUsecase _setActiveTargetAreasUsecase;

    public void SetUsecases(
        SelectInteractiveObjectUsecase selectInteractiveObjectUsecase,
        AddTargetAreaUsecase addTargetAreaUsecase,
        RemoveTargetAreaUsecase removeTargetAreaUseCase,
        ToggleTargetAreaLockedUsecase toggleTargetAreaLockedUsecase,
        ToggleTargetAreaVisibleUsecase toggleTargetAreaVisibleUsecase,
        ToggleTargetAreaUsecase toggleTargetAreaUsecase,
        GetTargetAreaUsecase getTargetAreaUsecase,
        ChangeObjectsInsideUsecase changeObjectsInsideUsecase,
        SetTargetAreaTransformUsecase setTargetAreaTransformUsecase,
        SetActiveTargetAreasUsecase setActiveTargetAreasUsecase
    )
    {
        _selectInteractiveObjectUsecase = selectInteractiveObjectUsecase;
        _addTargetAreaUsecase = addTargetAreaUsecase;
        _removeTargetAreaUsecase = removeTargetAreaUseCase;
        _toggleTargetAreaLockedUsecase = toggleTargetAreaLockedUsecase;
        _toggleTargetAreaVisibleUsecase = toggleTargetAreaVisibleUsecase;
        _toggleTargetAreaUsecase = toggleTargetAreaUsecase;
        _getTargetAreaUsecase = getTargetAreaUsecase;
        _changeObjectsInsideUsecase = changeObjectsInsideUsecase;
        _setTargetAreaTransformUsecase = setTargetAreaTransformUsecase;
        _setActiveTargetAreasUsecase = setActiveTargetAreasUsecase;
    }

    public void SelectTargetArea(string objectId)
    {
        _selectInteractiveObjectUsecase.SelectTargetArea(objectId);
    }

    public void AddTargetArea(TargetAreaDto targetArea)
    {
        _addTargetAreaUsecase.AddTargetArea(targetArea);
    }

    public void AddTargetAreas(List<TargetAreaDto> targetAreas)
    {
        _addTargetAreaUsecase.AddTargetAreas(targetAreas);
    }

    public void ToggleTargetAreaLocked(string objectId)
    {
        _toggleTargetAreaLockedUsecase.ToggleLocked(objectId);
    }

    public void SetTargetAreaLocked(string objectId, bool isLocked)
    {
        _toggleTargetAreaLockedUsecase.SetLocked(objectId, isLocked);
    }

    public void ToggleTargetAreaVisible(string objectId)
    {
        _toggleTargetAreaVisibleUsecase.ToggleVisible(objectId);
    }

    public void SetTargetAreaVisible(string objectId, bool isVisible)
    {
        _toggleTargetAreaVisibleUsecase.SetVisible(objectId, isVisible);
    }

    public void RemoveTargetArea(string objectId)
    {
        _removeTargetAreaUsecase.RemoveTargetArea(objectId);
    }

    public void RemoveTargetAreasByTaskId(string taskId)
    {
        _removeTargetAreaUsecase.RemoveTargetAreasByTaskId(taskId);
    }

    public List<string> GetTargetAreasByTaskId(string taskId)
    {
        return _getTargetAreaUsecase.GetTargetAreasByTaskId(taskId);
    }

    public TargetAreaDto GetTargetAreaById(string id)
    {
        return _getTargetAreaUsecase.GetTargetAreaById(id);
    }

    public void ChangeObjectsInside(string objectId, int number, string objectTag, TutorialObjectDto tutorialObjectData)
    {
        _changeObjectsInsideUsecase.ChangeObjectsInside(objectId, number, objectTag, tutorialObjectData);
    }

    public void SetTargetAreaTransform(string objectId, Vector3 position, Vector3 rotation, Vector3 scale, Vector3 childScale)
    {
        _setTargetAreaTransformUsecase.SetTargetAreaTransform(objectId, position, rotation, scale, childScale);
    }

    public void ToggleTransformGizmo(Transform transform)
    {
        GameObject.FindGameObjectWithTag("SelectTransformGizmo").GetComponent<SelectTransformGizmo>().EnableRuntimeTransformGameObj(transform);
    }

    public void SetStartingObjectsInside(string objectId)
    {
        _changeObjectsInsideUsecase.SetStartingObjectsInside(objectId);
    }

    public void SetStartingObjectsInsideForAll()
    {
        foreach (var targetArea in _getTargetAreaUsecase.GetAllTargetAreas())
        {
            _changeObjectsInsideUsecase.SetStartingObjectsInside(targetArea.id);
        }
    }

    public void SetObjectsInside(string objectId, HashSet<string> objectsInside, bool starting)
    {
        _changeObjectsInsideUsecase.SetObjectsInside(objectId, objectsInside, starting);
    }

    public void SetActiveTargetAreas(string taskId, DetectMode detectMode)
    {
        _setActiveTargetAreasUsecase.SetActiveTargetAreas(taskId, detectMode);
    }

    public List<TargetAreaDto> GetEditedTargetAreas()
    {
        return _getTargetAreaUsecase.GetEditedTargetAreas();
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

    public void AddListenerOnVisibleChanged(Action<VisibleChangedEventArgs> listener)
    {
        _toggleTargetAreaVisibleUsecase.OnChange(listener);
    }

    public void AddListenerOnDeleted(Action<TargetAreaDeletedEventArgs> listener)
    {
        _removeTargetAreaUsecase.OnChange(listener);
    }

    public void AddListenerOnTargetAreasToggled(Action<TargetAreaColliderChangedEventArgs> listener)
    {
        _toggleTargetAreaUsecase.OnChange(listener);
    }

    public void AddListenerOnObjectsInsideChanged(Action<ObjectsInsideChangedEventArgs> listener)
    {
        _changeObjectsInsideUsecase.OnChange(listener);
    }

    public void AddListenerOnActiveTargetAreasChanged(Action<ActiveTargetAreasChangedEventArgs> listener)
    {
        _setActiveTargetAreasUsecase.OnChange(listener);
    }

    public void AddListenerOnTransformChanged(Action<TransformChangedEventArgs> listener)
    {
        _setTargetAreaTransformUsecase.OnChange(listener);
    }

    public void AddListenerOnTargetAreasCleared(Action<TargetAreaDeletedEventArgs> listener)
    {
        _removeTargetAreaUsecase.OnChange(listener);
    }

    public void AddListenerOnStartingObjectsInsideChanged(Action<ObjectsInsideChangedEventArgs> listener)
    {
        _changeObjectsInsideUsecase.OnStartingObjectsInsideChange(listener);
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
    
    public void RemoveListenerOnVisibleChanged(Action<VisibleChangedEventArgs> listener)
    {
        _toggleTargetAreaVisibleUsecase.RemoveListener(listener);
    }
    
    public void RemoveListenerOnDeleted(Action<TargetAreaDeletedEventArgs> listener)
    {
        _removeTargetAreaUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnTargetAreasToggled(Action<TargetAreaColliderChangedEventArgs> listener)
    {
        _toggleTargetAreaUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnObjectsInsideChanged(Action<ObjectsInsideChangedEventArgs> listener)
    {
        _changeObjectsInsideUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnActiveTargetAreasChanged(Action<ActiveTargetAreasChangedEventArgs> listener)
    {
        _setActiveTargetAreasUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnTransformChanged(Action<TransformChangedEventArgs> listener)
    {
        _setTargetAreaTransformUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnTargetAreasCleared(Action<TargetAreaDeletedEventArgs> listener)
    {
        _removeTargetAreaUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnStartingObjectsInsideChanged(Action<ObjectsInsideChangedEventArgs> listener)
    {
        _changeObjectsInsideUsecase.RemoveStartingObjectsInsideListener(listener);
    }
}