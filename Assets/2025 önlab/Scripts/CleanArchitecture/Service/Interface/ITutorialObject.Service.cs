using System.Collections.Generic;
using UnityEngine;

public interface ITutorialObjectService
{
    GravityChangedEventArgs ToggleGravity(string objectId);
    GravityChangedEventArgs SetGravity(string objectId, bool useGravity);
    bool GetGravity(string objectId);
    PhaseThroughChangedEventArgs TogglePhaseThrough(string objectId);
    PhaseThroughChangedEventArgs SetPhaseThrough(string objectId, bool phaseThrough);
    bool GetTogglePhaseTrough(string objectId);
    void AddTutorialObject(TutorialObjectDto tutorialObjectData);
    void AddTutorialObjects(List<TutorialObjectDto> tutorialObjects);
    TutorialObjectDto RemoveTutorialObject(string objectId);
    bool GetShowTargetAreas();
    LockedChangedEventArgs ToggleLocked(string objectId);
    LockedChangedEventArgs SetLocked(string objectId, bool isLocked);
    bool GetLocked(string objectId);
    HoldableChangedEventArgs ToggleHoldableByPlayer(string objectId, CoopTaskPlayerType holdableByPlayer);
    HoldableChangedEventArgs SetHoldableByPlayer(string objectId, CoopTaskPlayerType holdableByPlayer);
    IsConvexChangedEventArgs ToggleIsConvex(string objectId);
    IsConvexChangedEventArgs SetIsConvex(string objectId, bool isConvex);
    ProportionalScaleChangedEventArgs ToggleProportionalScale(string objectId);
    ProportionalScaleChangedEventArgs SetProportionalScale(string objectId, bool proportionalScale);
    bool GetProportionalScale(string objectId);
    CoopTaskPlayerType GetHoldableByPlayer(string objectId);
    List<TutorialObjectDto> GetAllTutorialObjects();
    TutorialObjectDto GetTutorialObjectById(string id);
    TargetAreaColliderChangedEventArgs ToggleTargetAreas();
    TargetAreaColliderChangedEventArgs SetTargetAreas(string objectId, bool showTargetAreas);
    TutorialObjectNameChangedEventArgs SetTutorialObjectName(string objectId, string name);
    TutorialObjectTagChangedEventArgs SetTutorialObjectTag(string objectId, string tag);
    void SetTaskId(string taskId, string objectId);
    GetSelectedTutorialObjectDto GetSelectedTutorialObject();
    TransformChangedEventArgs SetTutorialObjectTransform(string objectId, Vector3 position, Vector3 rotation, Vector3 scale, Vector3 childScale);
    List<TutorialObjectDto> GetEditedTutorialObjects();
    void ClearTutorialObjects();
    void SetTutorialObjects(List<TutorialObjectDto> tutorialObjects);
    List<TutorialObjectDto> GetDeletedTutorialObjects();
}