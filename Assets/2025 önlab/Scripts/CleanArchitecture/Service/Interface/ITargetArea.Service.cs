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
    ProportionalScaleChangedEventArgs ToggleProportionalScale(string objectId);
    ProportionalScaleChangedEventArgs SetProportionalScale(string objectId, bool proportionalScale);
    bool GetProportionalScale(string objectId);
    List<string> GetTargetAreasByTaskId(string taskId);
    ObjectsInsideChangedEventArgs ChangeObjectsInside(string targetAreaId, int number, string objectTag, string objectId, TutorialObjectDto tutorialObjectData, string taskId);
    TransformChangedEventArgs SetTargetAreaTransform(string objectId, Vector3 position, Vector3 rotation, Vector3 scale, Vector3 childScale);
    TargetAreaDto GetTargetAreaById(string id);
    List<TargetAreaDto> GetAllTargetAreas();
    void SetObjectsInside(string objectId, HashSet<string> objectsInside);
    ActiveTargetAreasChangedEventArgs SetActiveTargetAreas(List<string> taskIds);
    List<TargetAreaDto> GetEditedTargetAreas();
    void ClearTargetAreas();
    void SetTargetAreas(List<TargetAreaDto> targetAreas);
    List<TargetAreaDto> GetDeletedTargetAreas();
}