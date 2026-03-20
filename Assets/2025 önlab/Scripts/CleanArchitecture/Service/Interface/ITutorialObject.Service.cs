public interface ITutorialObjectService
{
    GravityChangedEventArgs ToggleGravity();
    bool GetGravity(string objectId);
    PhaseThroughChangedEventArgs TogglePhaseThrough();
    bool GetTogglePhaseTrough(string objectId);
    void AddTutorialObject(TutorialObjectData tutorialObjectData);
    void RemoveTutorialObject(string objectId);
    LockedChangedEventArgs ToggleLocked();
    bool GetLocked(string objectId);
    HoldableChangedEventArgs ToggleHoldableByPlayer();
    bool GetHoldableByPlayer(string objectId);
}