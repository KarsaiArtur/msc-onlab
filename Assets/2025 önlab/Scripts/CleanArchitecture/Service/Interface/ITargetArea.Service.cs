using System.Collections.Generic;
using UnityEngine;

public interface ITargetAreaService
{
    void AddTargetArea(TargetAreaDto targetAreaData);
    void AddTargetAreas(List<TargetAreaDto> targetAreas);
    void RemoveTargetArea(string id);
    LockedChangedEventArgs ToggleLocked(string objectId);
    LockedChangedEventArgs SetLocked(string objectId, bool isLocked);
    VisibleChangedEventArgs ToggleVisible(string objectId);
    VisibleChangedEventArgs SetVisible(string objectId, bool isVisible);
    List<string> GetTargetAreasByTaskId(string taskId);
    ObjectsInsideChangedEventArgs ChangeObjectsInside(string objectId, int number, string objectTag, TutorialObjectDto tutorialObjectData);
    TransformChangedEventArgs SetTargetAreaTransform(string objectId, Vector3 position, Vector3 rotation, Vector3 scale, Vector3 childScale);
    TargetAreaDto GetTargetAreaById(string id);
    List<TargetAreaDto> GetAllTargetAreas();
    ObjectsInsideChangedEventArgs SetStartingObjectsInside(string objectId);
    void SetObjectsInside(string objectId, HashSet<string> objectsInside, bool starting);
    ActiveTargetAreasChangedEventArgs SetActiveTargetAreas(string taskId, DetectMode detectMode);
    List<TargetAreaDto> GetEditedTargetAreas();
    void ClearTargetAreas();
    void SetTargetAreas(List<TargetAreaDto> targetAreas);
}