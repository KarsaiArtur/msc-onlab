using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TargetAreaService : ITargetAreaService
{
    private Repository<TargetAreaData> _repository;

    public TargetAreaService(Repository<TargetAreaData> repository)
    {
        _repository = repository;
    }

    public void AddTargetArea(TargetAreaData targetAreaData)
    {
        _repository.AddItem(targetAreaData);
    }

    public void RemoveTargetArea(string objectId)
    {
        _repository.DeleteItemById(objectId);
    }

    public LockedChangedEventArgs ToggleLocked()
    {
        var tutorialObject = _repository.GetItemsByFilter(item => item.isSelected).FirstOrDefault();
        tutorialObject.isLocked = !tutorialObject.isLocked;
        var _isLocked = tutorialObject.isLocked;
        _repository.UpdateItem(tutorialObject);
        return new LockedChangedEventArgs(_isLocked, tutorialObject.Id);
    }

    public List<string> GetTargetAreasByTaskId(string taskId)
    {
        var targetAreas = _repository.GetItemsByFilter(item => item.taskID == taskId).ToArray();
        List<string> targetAreaIds = new List<string>();

        foreach (var targetArea in targetAreas)
        {
            targetAreaIds.Add(targetArea.Id);
        }

        return targetAreaIds;
    }

    public bool GetLocked(string objectId)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        return tutorialObject.isLocked;
    }
}