
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TutorialObjectService : ITutorialObjectService
{
    private Repository<TutorialObjectDto> _repository;
    private Repository<TutorialObjectDto> _repositoryDeleted;

    public TutorialObjectService(Repository<TutorialObjectDto> repository, Repository<TutorialObjectDto> repositoryDeleted)
    {
        _repository = repository;
        _repositoryDeleted = repositoryDeleted;
    }

    public GravityChangedEventArgs ToggleGravity()
    {
        var tutorialObject = _repository.GetItemsByFilter(item => item.isSelected).FirstOrDefault();
        tutorialObject.useGravity = !tutorialObject.useGravity;
        tutorialObject.isEdited = true;
        var _useGravity = tutorialObject.useGravity;
        _repository.UpdateItem(tutorialObject);
        return new GravityChangedEventArgs(_useGravity, tutorialObject.id);
    }

    public bool GetGravity(string objectId)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        return tutorialObject.useGravity;
    }

    public PhaseThroughChangedEventArgs TogglePhaseThrough()
    {
        var tutorialObject = _repository.GetItemsByFilter(item => item.isSelected).FirstOrDefault();
        tutorialObject.phaseThrough = !tutorialObject.phaseThrough;
        tutorialObject.isEdited = true;
        var _usePhaseTrough = tutorialObject.phaseThrough;
        _repository.UpdateItem(tutorialObject);
        return new PhaseThroughChangedEventArgs(_usePhaseTrough, tutorialObject.id);
    }

    public bool GetTogglePhaseTrough(string objectId)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        return tutorialObject.phaseThrough;
    }

    public void AddTutorialObject(TutorialObjectDto tutorialObjectData)
    {
        _repository.AddItem(tutorialObjectData);
    }

    public void RemoveTutorialObject(string id)
    {
        var tutorialObject = _repository.GetItemById(id);
        _repository.DeleteItemById(id);
        if (tutorialObject.isNew == false)
        {
            _repositoryDeleted.AddItem(tutorialObject);
        }
    }

    public LockedChangedEventArgs ToggleLocked()
    {
        var tutorialObject = _repository.GetItemsByFilter(item => item.isSelected).FirstOrDefault();
        tutorialObject.isLocked = !tutorialObject.isLocked;
        tutorialObject.isEdited = true;
        var _isLocked = tutorialObject.isLocked;
        _repository.UpdateItem(tutorialObject);
        return new LockedChangedEventArgs(_isLocked, tutorialObject.id);
    }

    public bool GetLocked(string objectId)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        return tutorialObject.isLocked;
    }

    public HoldableChangedEventArgs ToggleHoldableByPlayer()
    {
        var tutorialObject = _repository.GetItemsByFilter(item => item.isSelected).FirstOrDefault();
        tutorialObject.holdableByPlayer = !tutorialObject.holdableByPlayer;
        tutorialObject.isEdited = true;
        var _holdableByPlayer = tutorialObject.holdableByPlayer;
        _repository.UpdateItem(tutorialObject);
        return new HoldableChangedEventArgs(_holdableByPlayer, tutorialObject.id);
    }

    public bool GetHoldableByPlayer(string objectId)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        return tutorialObject.holdableByPlayer;
    }

    public List<TutorialObjectDto> GetAllTutorialObjects()
    {
        return _repository.GetItems();
    }

    public TutorialObjectDto GetTutorialObjectById(string id)
    {
        return _repository.GetItemById(id);
    }

    public TargetAreaColliderChangedEventArgs ToggleTargetAreas()
    {
        var tutorialObject = _repository.GetItemsByFilter(item => item.isSelected).FirstOrDefault();
        tutorialObject.showTargetAreas = !tutorialObject.showTargetAreas;
        var _showTargetAreas = tutorialObject.showTargetAreas;
        _repository.UpdateItem(tutorialObject);
        return new TargetAreaColliderChangedEventArgs(_showTargetAreas, tutorialObject.taskId, tutorialObject.id);
    }

    public TutorialObjectNameChangedEventArgs SetTutorialObjectName(string name)
    {
        var tutorialObject = _repository.GetItemsByFilter(item => item.isSelected).FirstOrDefault();
        tutorialObject.name = name;
        tutorialObject.isEdited = true;
        var _newName = tutorialObject.name;
        _repository.UpdateItem(tutorialObject);
        return new TutorialObjectNameChangedEventArgs(tutorialObject.id, _newName);
    }

    public TutorialObjectTagChangedEventArgs SetTutorialObjectTag(string tag)
    {
        var tutorialObject = _repository.GetItemsByFilter(item => item.isSelected).FirstOrDefault();
        tutorialObject.tagName = tag;
        tutorialObject.isEdited = true;
        var _newTag = tutorialObject.tagName;
        _repository.UpdateItem(tutorialObject);
        return new TutorialObjectTagChangedEventArgs(tutorialObject.id, _newTag);
    }

    public void SetTaskId(string taskId)
    {
        var tutorialObject = _repository.GetItemsByFilter(item => item.isSelected).FirstOrDefault();
        tutorialObject.taskId = taskId;
        tutorialObject.isEdited = true;
        _repository.UpdateItem(tutorialObject);
    }

    public GetSelectedTutorialObjectDto GetSelectedTutorialObject()
    {
        var tutorialObject = _repository.GetItemsByFilter(item => item.isSelected).FirstOrDefault();
        int index = _repository.GetItems().IndexOf(tutorialObject);
        string objectId = tutorialObject != null ? tutorialObject.id : null;
        return new GetSelectedTutorialObjectDto(index, objectId);
    }

    public void SetTutorialObjectTransform(string objectId, Vector3 position, Vector3 rotation, Vector3 scale)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        tutorialObject.position = new Vector3Data(position);
        tutorialObject.rotation = new Vector3Data(rotation);
        tutorialObject.scale = new Vector3Data(scale);
        tutorialObject.isEdited = true;
        _repository.UpdateItem(tutorialObject);
    }

    public List<TutorialObjectDto> GetEditedTutorialObjects()
    {
        return _repository.GetItemsByFilter(item => item.isEdited);
    }

    public void ClearTutorialObjects()
    {
        _repository.ClearItems();
    }

    public void SetTutorialObjects(List<TutorialObjectDto> tutorialObjects)
    {
        _repository.ClearItems();
        _repository.AddItems(tutorialObjects);
    }
}