using System.Collections.Generic;

public interface ITargetAreaService
{
    void AddTargetArea(TargetAreaData targetAreaData);
    void RemoveTargetArea(string id);
    LockedChangedEventArgs ToggleLocked();
    List<string> GetTargetAreasByTaskId(string taskId);
}