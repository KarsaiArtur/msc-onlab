using System;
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

    public void SetUsecases(
        ToggleGravityUsecase toggleGravityUsecase,
        TogglePhaseThroughUsecase phaseThroughUsecase,
        SelectInteractiveObjectUsecase selectUsecase,
        AddTutorialObjectUsecase addUsecase,
        ToggleTutorialObjectLockedUsecase toggleTutorialObjectLockedUsecase,
        RemoveTutorialObjectUsecase removeTutorialObjectLockedUsecase,
        ToggleHoldableByUserUsecase toggleHoldableByUserUsecase
    ) {
        _toggleGravityUsecase = toggleGravityUsecase;
        _togglePhaseTroughUsecase = phaseThroughUsecase;
        _selectTutorialObjectUsecase = selectUsecase;
        _addTutorialObjectUsecase = addUsecase;
        _toggleTutorialObjectLockedUsecase = toggleTutorialObjectLockedUsecase;
        _removeTutorialObjectUsecase = removeTutorialObjectLockedUsecase;
        _toggleHoldableByUserUsecase = toggleHoldableByUserUsecase;
    }

    public void ToggleGravity()
    {
        _toggleGravityUsecase.ToggleGravity();
    }

    public void TogglePhaseThrough()
    {
        _togglePhaseTroughUsecase.TogglePhaseThrough();
    }

    public void SelectTutorialObject(string objectId)
    {
        _selectTutorialObjectUsecase.SelectTutorialObject(objectId);
    }

    public void AddObject(TutorialObjectData tutorialObject)
    {
        _addTutorialObjectUsecase.AddTutorialObject(tutorialObject);
    }

    public void RemoveTutorialObject(string objectId, string taskId)
    {
        AppInit.Instance.TargetAreaPresenter.RemoveTargetAreasByTaskId(taskId);
        _removeTutorialObjectUsecase.RemoveTutorialObject(objectId);
    }

    public void ToggleTutorialObjectLocked()
    {
        _toggleTutorialObjectLockedUsecase.ToggleLocked();
    }

    public void ToggleHoldableByPlayer()
    {
        _toggleHoldableByUserUsecase.ToggleHoldableByPlayer();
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
}