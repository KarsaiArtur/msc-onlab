using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TargetAreaService : ITargetAreaService
{
    private Repository<TargetAreaDto> _repository;
    private Repository<TargetAreaDto> _repositoryDeleted;

    public TargetAreaService(Repository<TargetAreaDto> repository, Repository<TargetAreaDto> repositoryDeleted)
    {
        _repository = repository;
        _repositoryDeleted = repositoryDeleted;
    }

    public void AddTargetArea(TargetAreaDto targetAreaData)
    {
        var existingItem = _repository.GetItemsByFilter(item => item.id == targetAreaData.id).FirstOrDefault();
        if (existingItem != null)
            return;

        _repository.AddItem(targetAreaData);
    }

    public void AddTargetAreas(List<TargetAreaDto> targetAreas)
    {
        var existingItemIds = _repository.GetItems().Select(item => item.id).ToList();
        foreach (var targetArea in targetAreas)
        {
            if (!existingItemIds.Contains(targetArea.id))
            {
                _repository.AddItem(targetArea);
            }
        }
        _repository.AddItems(targetAreas);
    }

    public void RemoveTargetArea(string objectId)
    {
        var targetArea = _repository.GetItemById(objectId);
        if (targetArea == null)
            return;
        _repository.DeleteItemById(objectId);
        if (targetArea.isNew == false)
        {
            _repositoryDeleted.AddItem(targetArea);
        }
    }

    public LockedChangedEventArgs ToggleLocked(string objectId)
    {
        var targetArea = _repository.GetItemById(objectId);
        targetArea.isLocked = !targetArea.isLocked;
        targetArea.isEdited = true;
        var _isLocked = targetArea.isLocked;
        _repository.UpdateItem(targetArea);
        return new LockedChangedEventArgs(_isLocked, targetArea.id);
    }

    public LockedChangedEventArgs SetLocked(string objectId, bool isLocked)
    {
        var targetArea = _repository.GetItemById(objectId);
        targetArea.isLocked = isLocked;
        targetArea.isEdited = true;
        var _isLocked = targetArea.isLocked;
        _repository.UpdateItem(targetArea);
        return new LockedChangedEventArgs(_isLocked, targetArea.id);
    }

    public VisibleChangedEventArgs ToggleVisible(string objectId)
    {
        var targetArea = _repository.GetItemById(objectId);
        targetArea.isVisible = !targetArea.isVisible;
        targetArea.isEdited = true;
        _repository.UpdateItem(targetArea);
        return new VisibleChangedEventArgs(targetArea.isVisible, targetArea.id);
    }

    public VisibleChangedEventArgs SetVisible(string objectId, bool isVisible)
    {
        var targetArea = _repository.GetItemById(objectId);
        targetArea.isVisible = isVisible;
        targetArea.isEdited = true;
        _repository.UpdateItem(targetArea);
        return new VisibleChangedEventArgs(targetArea.isVisible, targetArea.id);
    }

    public List<string> GetTargetAreasByTaskId(string taskId)
    {
        var targetAreas = _repository.GetItemsByFilter(item => item.taskId == taskId).ToArray();
        List<string> targetAreaIds = new List<string>();

        foreach (var targetArea in targetAreas)
        {
            targetAreaIds.Add(targetArea.id);
        }

        return targetAreaIds;
    }

    public bool GetLocked(string objectId)
    {
        var targetArea = _repository.GetItemById(objectId);
        return targetArea.isLocked;
    }

    public ObjectsInsideChangedEventArgs ChangeObjectsInside(string objectId, int number, string objectTag, TutorialObjectDto tutorialObjectData)
    {
        if (objectId == "init")
        {
            var targetAreas = _repository.GetItemsByFilter(item => item.isActive).ToList();
            HashSet<string> allObjectsInsideInit = new HashSet<string>();
            foreach (var item in targetAreas)
            {
                allObjectsInsideInit.UnionWith(item.startingObjectsInside);
            }
            return new ObjectsInsideChangedEventArgs(null, null, allObjectsInsideInit, true);
        }

        var targetArea = _repository.GetItemById(objectId);
        bool activeChanged = false;

        if (tutorialObjectData != null && targetArea.detectMode == DetectMode.DETECT_OBJECTS && objectTag == "InteractiveObject" && tutorialObjectData.tagName == targetArea.tagName)
        {
            if (number > 0)
            {
                targetArea.objectsInside.Add(tutorialObjectData.id);
            }
            else
            {
                targetArea.objectsInside.Remove(tutorialObjectData.id);
            }
            //targetArea.objectInsideIds += number;
            activeChanged = true;
        }
        if (targetArea.detectMode == DetectMode.DETECT_PLAYERS && objectTag == "PlayerCharacter")
        {
            if (number > 0)
            {
                targetArea.objectsInside.Add("Player");
            }
            else
            {
                targetArea.objectsInside.Remove("Player");
            }
            //targetArea.objectInsideIds += number;
            activeChanged = true;
        }

        _repository.UpdateItem(targetArea);

        HashSet<string> allObjectsInside = new HashSet<string>();
        foreach (var item in _repository.GetItemsByFilter(item => item.taskId == targetArea.taskId))
        {
            allObjectsInside.UnionWith(item.objectsInside);
        }

        activeChanged = activeChanged && targetArea.isActive;

        return new ObjectsInsideChangedEventArgs(targetArea.id, targetArea.taskId, allObjectsInside, activeChanged);
    }

    public TransformChangedEventArgs SetTargetAreaTransform(string objectId, Vector3 position, Vector3 rotation, Vector3 scale, Vector3 childScale)
    {
        var targetArea = _repository.GetItemById(objectId);
        targetArea.position = new Vector3Data(position);
        targetArea.rotation = new Vector3Data(rotation);
        targetArea.scale = new Vector3Data(scale);
        targetArea.childScale = new Vector3Data(childScale);
        targetArea.isEdited = true;
        _repository.UpdateItem(targetArea);
        return new TransformChangedEventArgs(childScale, objectId);
    }

    public TargetAreaDto GetTargetAreaById(string id)
    {
        return _repository.GetItemById(id);
    }

    public List<TargetAreaDto> GetAllTargetAreas()
    {
        return _repository.GetItems();
    }

    public ObjectsInsideChangedEventArgs SetStartingObjectsInside(string objectId)
    {
        var targetArea = _repository.GetItemById(objectId);

        if (targetArea.startingObjectsInside.Count == targetArea.objectsInside.Count)
            return new ObjectsInsideChangedEventArgs(null, null, null, false);

        targetArea.startingObjectsInside.UnionWith(targetArea.objectsInside);
        _repository.UpdateItem(targetArea);
        return new ObjectsInsideChangedEventArgs(targetArea.id, targetArea.taskId, targetArea.startingObjectsInside, false);
    }

    public void SetObjectsInside(string objectId, HashSet<string> objectsInside, bool starting)
    {
        var targetArea = _repository.GetItemById(objectId);
        if (targetArea == null)
            return;

        if (starting)
        {
            targetArea.startingObjectsInside = objectsInside;
        }
        else
        {
            targetArea.objectsInside = objectsInside;
        }

        _repository.UpdateItem(targetArea);
    }

    public ActiveTargetAreasChangedEventArgs SetActiveTargetAreas(string taskId, DetectMode detectMode)
    {
        _repository.UpdateByFilter(item =>
        {
            if (item.taskId == taskId)
            {
                item.isActive = true;
                item.detectMode = detectMode;
            }
            else
            {
                item.isActive = false;
            }
            return item;
        });
        
        int startingObjectsInside = 0;

        var activeTargetAreas = _repository.GetItemsByFilter(item => item.isActive).ToList();

        foreach (var item in activeTargetAreas)
        {
            startingObjectsInside += item.startingObjectsInside.Count;
        }

        return new ActiveTargetAreasChangedEventArgs(startingObjectsInside, activeTargetAreas.Select(x => x.id).ToList());
    }
    
    public List<TargetAreaDto> GetEditedTargetAreas()
    {
        var editedTargetAreas = _repository.GetItemsByFilter(item => item.isEdited == true).ToArray();
        return new List<TargetAreaDto>(editedTargetAreas);
    }

    public void ClearTargetAreas()
    {
        _repository.ClearItems();
    }

    public void SetTargetAreas(List<TargetAreaDto> targetAreas)
    {
        _repository.ClearItems();
        _repository.AddItems(targetAreas);
    }
}