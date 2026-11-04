using System;
using System.Collections.Generic;
using UnityEngine;

public class TutorialObjectPresenter : MonoBehaviour
{
    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }
    
    private ToggleGravityUsecase _toggleGravityUsecase;
    private TogglePhaseThroughUsecase _togglePhaseTroughUsecase;
    private SelectInteractiveObjectUsecase _selectTutorialObjectUsecase;
    private AddTutorialObjectUsecase _addTutorialObjectUsecase;
    private ToggleTutorialObjectLockedUsecase _toggleTutorialObjectLockedUsecase;
    private RemoveTutorialObjectUsecase _removeTutorialObjectUsecase;
    private ToggleHoldableByUserUsecase _toggleHoldableByUserUsecase;
    private ToggleIsConvexUsecase _toggleIsConvexUsecase;
    private GetTutorialObjectUsecase _getTutorialObjectUsecase;
    private ToggleTargetAreaUsecase _toggleTargetAreaUsecase;
    private GetShowTargetAreasUsecase _getShowTargetAreasUsecase;
    private SetTutorialObjectNameUsecase _setTutorialObjectNameUsecase;
    private SetTaskIdUsecase _setTaskIdUsecase;
    private SetTutorialObjectTransformUsecase _setTutorialObjectTransformUsecase;
    private SetTutorialObjectTagUsecase _setTutorialObjectTagUsecase;
    private ToggleTutorialobjectProportionalScaleUsecase _toggleTutorialobjectProportionalScaleUsecase;

    public void SetUsecases
    (
        ToggleGravityUsecase toggleGravityUsecase,
        TogglePhaseThroughUsecase phaseThroughUsecase,
        SelectInteractiveObjectUsecase selectUsecase,
        AddTutorialObjectUsecase addUsecase,
        ToggleTutorialObjectLockedUsecase toggleTutorialObjectLockedUsecase,
        RemoveTutorialObjectUsecase removeTutorialObjectUsecase,
        ToggleHoldableByUserUsecase toggleHoldableByUserUsecase,
        ToggleIsConvexUsecase toggleIsConvexUsecase,
        GetTutorialObjectUsecase getTutorialObjectUsecase,
        ToggleTargetAreaUsecase toggleTargetAreaUsecase,
        SetTutorialObjectNameUsecase setTutorialObjectNameUsecase,
        SetTutorialObjectTagUsecase setTutorialObjectTagUsecase,
        SetTaskIdUsecase setTaskIdUsecase,
        SetTutorialObjectTransformUsecase setTutorialObjectTransformUsecase,
        GetShowTargetAreasUsecase getShowTargetAreasUsecase,
        ToggleTutorialobjectProportionalScaleUsecase toggleTutorialobjectProportionalScaleUsecase
    )
    {
        _toggleGravityUsecase = toggleGravityUsecase;
        _togglePhaseTroughUsecase = phaseThroughUsecase;
        _selectTutorialObjectUsecase = selectUsecase;
        _addTutorialObjectUsecase = addUsecase;
        _toggleTutorialObjectLockedUsecase = toggleTutorialObjectLockedUsecase;
        _removeTutorialObjectUsecase = removeTutorialObjectUsecase;
        _toggleHoldableByUserUsecase = toggleHoldableByUserUsecase;
        _toggleIsConvexUsecase = toggleIsConvexUsecase;
        _getTutorialObjectUsecase = getTutorialObjectUsecase;
        _toggleTargetAreaUsecase = toggleTargetAreaUsecase;
        _setTutorialObjectNameUsecase = setTutorialObjectNameUsecase;
        _setTaskIdUsecase = setTaskIdUsecase;
        _setTutorialObjectTransformUsecase = setTutorialObjectTransformUsecase;
        _setTutorialObjectTagUsecase = setTutorialObjectTagUsecase;
        _getShowTargetAreasUsecase = getShowTargetAreasUsecase;
        _toggleTutorialobjectProportionalScaleUsecase = toggleTutorialobjectProportionalScaleUsecase;
    }

    public void ToggleGravity(string objectId)
    {
        _toggleGravityUsecase.ToggleGravity(objectId);
    }

    public void SetGravity(string objectId, bool useGravity)
    {
        _toggleGravityUsecase.SetGravity(objectId, useGravity);
    }

    public void TogglePhaseThrough(string objectId)
    {
        _togglePhaseTroughUsecase.TogglePhaseThrough(objectId);
    }

    public void SetPhaseThrough(string objectId, bool phaseThrough)
    {
        _togglePhaseTroughUsecase.SetPhaseThrough(objectId, phaseThrough);
    }

    public void SelectTutorialObject(string objectId)
    {
        _selectTutorialObjectUsecase.SelectTutorialObject(objectId);
    }

    public void AddObject(TutorialObjectDto tutorialObject)
    {
        _addTutorialObjectUsecase.AddTutorialObject(tutorialObject);
    }

    public void AddObjects(List<TutorialObjectDto> tutorialObjects)
    {
        _addTutorialObjectUsecase.AddTutorialObjects(tutorialObjects);
    }

    public void RemoveTutorialObject(string objectId)
    {
        _removeTutorialObjectUsecase.RemoveTutorialObject(objectId);
    }

    public void ToggleTutorialObjectLocked(string objectId)
    {
        _toggleTutorialObjectLockedUsecase.ToggleLocked(objectId);
    }

    public void SetTutorialObjectLocked(string objectId, bool isLocked)
    {
        _toggleTutorialObjectLockedUsecase.SetLocked(objectId, isLocked);
    }

    public void ToggleHoldableByPlayer(string objectId, CoopTaskPlayerType playerType)
    {
        _toggleHoldableByUserUsecase.ToggleHoldableByPlayer(objectId, playerType);
    }

    public void SetHoldableByPlayer(string objectId, CoopTaskPlayerType holdableByPlayer)
    {
        _toggleHoldableByUserUsecase.SetHoldableByPlayer(objectId, holdableByPlayer);
    }

    public void ToggleIsConvex(string objectId)
    {
        _toggleIsConvexUsecase.ToggleIsConvex(objectId);
    }

    public void SetIsConvex(string objectId, bool isConvex)
    {
        _toggleIsConvexUsecase.SetIsConvex(objectId, isConvex);
    }

    public void ToggleProportionalScale(string objectId)
    {
        _toggleTutorialobjectProportionalScaleUsecase.ToggleProportionalScale(objectId);
    }

    public void SetProportionalScale(string objectId, bool proportionalScale)
    {
        _toggleTutorialobjectProportionalScaleUsecase.SetProportionalScale(objectId, proportionalScale);
    }

    public bool GetProportionalScale(string objectId)
    {
        return _toggleTutorialobjectProportionalScaleUsecase.GetProportionalScale(objectId);
    }

    public List<TutorialObjectDto> GetAllTutorialObjects()
    {
        return _getTutorialObjectUsecase.GetAllTutorialObjects();
    }

    public TutorialObjectDto GetTutorialObjectById(string id)
    {
        return _getTutorialObjectUsecase.GetTutorialObjectById(id);
    }

    public void ToggleTargetAreas()
    {
        _toggleTargetAreaUsecase.ToggleTargetAreas();
    }

    public bool GetShowTargetAreas()
    {
        return _getShowTargetAreasUsecase.GetShowTargetAreas();
    }

    public void SetTargetAreas(string objectId, bool showTargetAreas)
    {
        _toggleTargetAreaUsecase.SetTargetAreas(objectId, showTargetAreas);
    }

    public void SetTutorialObjectName(string objectId, string name)
    {
        _setTutorialObjectNameUsecase.SetTutorialObjectName(objectId, name);
    }

    public void SetTutorialObjectTag(string objectId, string tag)
    {
        _setTutorialObjectTagUsecase.SetTutorialObjectTag(objectId, tag);
    }

    public void SetTaskId(string taskId, string objectId)
    {
        _setTaskIdUsecase.SetTaskId(taskId, objectId);
    }

    public GetSelectedTutorialObjectDto GetSelectedTutorialObject()
    {
        return _getTutorialObjectUsecase.GetSelectedTutorialObject();
    }

    public void SetTutorialObjectTransform(string objectId, Vector3 position, Vector3 rotation, Vector3 scale, Vector3 childScale)
    {
        _setTutorialObjectTransformUsecase.SetTutorialObjectTransform(objectId, position, rotation, scale, childScale);
    }

    public void ToggleTransformGizmo(Transform transform)
    {
        GameObject.FindGameObjectWithTag("SelectTransformGizmo").GetComponent<SelectTransformGizmo>().EnableRuntimeTransformGameObj(transform);
    }

    public List<TutorialObjectDto> GetEditedTutorialObjects()
    {
        return _getTutorialObjectUsecase.GetEditedTutorialObjects();
    }

    public void ClearTutorialObjects()
    {
        _removeTutorialObjectUsecase.ClearTutorialObjects();
    }

    //Add Listeners
    public void AddListenerOnGravityChanged(Action<GravityChangedEventArgs> listener)
    {
        _toggleGravityUsecase.OnChange(listener);
    }

    public void AddListenerOnPhaseThroughChanged(Action<PhaseThroughChangedEventArgs> listener)
    {
        _togglePhaseTroughUsecase.OnChange(listener);
    }

    public void AddListenerOnSelectedChanged(Action<SelectedChangedEventArgs> listener)
    {
        _selectTutorialObjectUsecase.OnChange(listener);
    }

    public void AddListenerOnLockedChanged(Action<LockedChangedEventArgs> listener)
    {
        _toggleTutorialObjectLockedUsecase.OnChange(listener);
    }

    public void AddListenerOnDeleted(Action<TutorialObjectDeletedEventArgs> listener)
    {
        _removeTutorialObjectUsecase.OnChange(listener);
    }

    public void AddListenerOnHoldableChanged(Action<HoldableChangedEventArgs> listener)
    {
        _toggleHoldableByUserUsecase.OnChange(listener);
    }

    public void AddListenerOnIsConvexChanged(Action<IsConvexChangedEventArgs> listener)
    {
        _toggleIsConvexUsecase.OnChange(listener);
    }

    public void AddListenerOnProportionalScaleChanged(Action<ProportionalScaleChangedEventArgs> listener)
    {
        _toggleTutorialobjectProportionalScaleUsecase.OnChange(listener);
    }

    public void AddListenerAdded(Action<EventArgs> listener)
    {
        _addTutorialObjectUsecase.OnChange(listener);
    }

    public void AddListenerOnTargetAreaToggled(Action<TargetAreaColliderChangedEventArgs> listener)
    {
        _toggleTargetAreaUsecase.OnChange(listener);
    }

    public void AddListenerOnTutorialObjectNameChanged(Action<TutorialObjectNameChangedEventArgs> listener)
    {
        _setTutorialObjectNameUsecase.OnChange(listener);
    }

    public void AddListenerOnTutorialObjectTagChanged(Action<TutorialObjectTagChangedEventArgs> listener)
    {
        _setTutorialObjectTagUsecase.OnChange(listener);
    }

    public void AddListenerOnTransformChanged(Action<TransformChangedEventArgs> listener)
    {
        _setTutorialObjectTransformUsecase.OnChange(listener);
    }
    public void AddListenerOnObjectsCleared(Action<TutorialObjectDeletedEventArgs> listener)
    {
        _removeTutorialObjectUsecase.OnChange(listener);
    }

    //Remove Listeners
    public void RemoveListenerOnGravityChanged(Action<GravityChangedEventArgs> listener)
    {
        _toggleGravityUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnPhaseThroughChanged(Action<PhaseThroughChangedEventArgs> listener)
    {
        _togglePhaseTroughUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnSelectedChanged(Action<SelectedChangedEventArgs> listener)
    {
        _selectTutorialObjectUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnLockedChanged(Action<LockedChangedEventArgs> listener)
    {
        _toggleTutorialObjectLockedUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnDeleted(Action<TutorialObjectDeletedEventArgs> listener)
    {
        _removeTutorialObjectUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnHoldableChanged(Action<HoldableChangedEventArgs> listener)
    {
        _toggleHoldableByUserUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnIsConvexChanged(Action<IsConvexChangedEventArgs> listener)
    {
        _toggleIsConvexUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnProportionalScaleChanged(Action<ProportionalScaleChangedEventArgs> listener)
    {
        _toggleTutorialobjectProportionalScaleUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnAdded(Action<EventArgs> listener)
    {
        _addTutorialObjectUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnTargetAreaToggled(Action<TargetAreaColliderChangedEventArgs> listener)
    {
        _toggleTargetAreaUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnTutorialObjectNameChanged(Action<TutorialObjectNameChangedEventArgs> listener)
    {
        _setTutorialObjectNameUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnTutorialObjectTagChanged(Action<TutorialObjectTagChangedEventArgs> listener)
    {
        _setTutorialObjectTagUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnTransformChanged(Action<TransformChangedEventArgs> listener)
    {
        _setTutorialObjectTransformUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnObjectsCleared(Action<TutorialObjectDeletedEventArgs> listener)
    {
        _removeTutorialObjectUsecase.RemoveListener(listener);
    }
}