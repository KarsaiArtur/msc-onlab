using System.Collections.Generic;
using UnityEngine;

public interface ITutorialObjectService
{
    GravityChangedEventArgs ToggleGravity();
    bool GetGravity(string objectId);
    PhaseThroughChangedEventArgs TogglePhaseThrough();
    bool GetTogglePhaseTrough(string objectId);
    void AddTutorialObject(TutorialObjectDto tutorialObjectData);
    void RemoveTutorialObject(string objectId);
    LockedChangedEventArgs ToggleLocked();
    bool GetLocked(string objectId);
    HoldableChangedEventArgs ToggleHoldableByPlayer();
    bool GetHoldableByPlayer(string objectId);
    List<TutorialObjectDto> GetAllTutorialObjects();
    TutorialObjectDto GetTutorialObjectById(string id);
    TargetAreaColliderChangedEventArgs ToggleTargetAreas();
    TutorialObjectNameChangedEventArgs SetTutorialObjectName(string name);
    TutorialObjectTagChangedEventArgs SetTutorialObjectTag(string tag);
    void SetTaskId(string taskId);
    GetSelectedTutorialObjectDto GetSelectedTutorialObject();
    void SetTutorialObjectTransform(string objectId, Vector3 position, Vector3 rotation, Vector3 scale);
    List<TutorialObjectDto> GetEditedTutorialObjects();
    void ClearTutorialObjects();
    void SetTutorialObjects(List<TutorialObjectDto> tutorialObjects);
}