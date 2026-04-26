using System.Collections.Generic;
using UnityEngine;

public interface ITargetAreaService
{
    void AddTargetArea(TargetAreaDto targetAreaData);
    void RemoveTargetArea(string id);
    LockedChangedEventArgs ToggleLocked();
    List<string> GetTargetAreasByTaskId(string taskId);
    ObjectsInsideChangedEventArgs ChangeObjectsInside(string objectId, int number, string objectTag, TutorialObjectDto tutorialObjectData);
    void SetTargetAreaTransform(string objectId, Vector3 position, Vector3 rotation, Vector3 scale);
    TargetAreaDto GetTargetAreaById(string id);
    List<TargetAreaDto> GetAllTargetAreas();
    void SetStartingObjectsInside(string objectId);
    int SetActiveTargetAreas(string taskId, DetectMode detectMode);
    List<TargetAreaDto> GetEditedTargetAreas();
    void ClearTargetAreas();
    void SetTargetAreas(List<TargetAreaDto> targetAreas);
}