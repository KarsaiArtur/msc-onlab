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

    public GravityChangedEventArgs ToggleGravity(string objectId)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        tutorialObject.useGravity = !tutorialObject.useGravity;
        tutorialObject.isEdited = true;
        var _useGravity = tutorialObject.useGravity;
        _repository.UpdateItem(tutorialObject);
        return new GravityChangedEventArgs(_useGravity, tutorialObject.id);
    }

    public GravityChangedEventArgs SetGravity(string objectId, bool useGravity)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        tutorialObject.useGravity = useGravity;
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

    public PhaseThroughChangedEventArgs TogglePhaseThrough(string objectId)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        tutorialObject.phaseThrough = !tutorialObject.phaseThrough;
        tutorialObject.isEdited = true;
        var _usePhaseTrough = tutorialObject.phaseThrough;
        _repository.UpdateItem(tutorialObject);
        return new PhaseThroughChangedEventArgs(_usePhaseTrough, tutorialObject.id);
    }

    public PhaseThroughChangedEventArgs SetPhaseThrough(string objectId, bool phaseThrough)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        tutorialObject.phaseThrough = phaseThrough;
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
        var existingItem = _repository.GetItemsByFilter(item => item.id == tutorialObjectData.id).FirstOrDefault();
        if (existingItem != null)
            return;
        _repository.AddItem(tutorialObjectData);
    }

    public void AddTutorialObjects(List<TutorialObjectDto> tutorialObjects)
    {
        var existingItemIds = _repository.GetItems().Select(item => item.id).ToList();
        foreach (var tutorialObject in tutorialObjects)
        {
            if (!existingItemIds.Contains(tutorialObject.id))
            {
                _repository.AddItem(tutorialObject);
            }
        }
    }

    public TutorialObjectDto RemoveTutorialObject(string objectId)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        _repository.DeleteItemById(objectId);
        if (tutorialObject.isNew == false)
        {
            _repositoryDeleted.AddItem(tutorialObject);
        }
        return tutorialObject;
    }

    public LockedChangedEventArgs ToggleLocked(string objectId)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        tutorialObject.isLocked = !tutorialObject.isLocked;
        tutorialObject.isEdited = true;
        var _isLocked = tutorialObject.isLocked;
        _repository.UpdateItem(tutorialObject);
        return new LockedChangedEventArgs(_isLocked, tutorialObject.id);
    }

    public LockedChangedEventArgs SetLocked(string objectId, bool isLocked)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        tutorialObject.isLocked = isLocked;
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

    public HoldableChangedEventArgs ToggleHoldableByPlayer(string objectId, CoopTaskPlayerType holdableByPlayer)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        switch(tutorialObject.holdableByPlayer)
        {
            case CoopTaskPlayerType.NONE:
                tutorialObject.holdableByPlayer = holdableByPlayer;
                break;
            case CoopTaskPlayerType.PLAYER_ONE:
                if (holdableByPlayer == CoopTaskPlayerType.PLAYER_ONE)
                    tutorialObject.holdableByPlayer = CoopTaskPlayerType.NONE;
                else if (holdableByPlayer == CoopTaskPlayerType.PLAYER_TWO)
                    tutorialObject.holdableByPlayer = CoopTaskPlayerType.BOTH;
                break;
            case CoopTaskPlayerType.PLAYER_TWO:
                if (holdableByPlayer == CoopTaskPlayerType.PLAYER_ONE)
                    tutorialObject.holdableByPlayer = CoopTaskPlayerType.BOTH;
                else if (holdableByPlayer == CoopTaskPlayerType.PLAYER_TWO)
                    tutorialObject.holdableByPlayer = CoopTaskPlayerType.NONE;
                break;
            case CoopTaskPlayerType.BOTH:
                if (holdableByPlayer == CoopTaskPlayerType.PLAYER_ONE)
                    tutorialObject.holdableByPlayer = CoopTaskPlayerType.PLAYER_TWO;
                else if (holdableByPlayer == CoopTaskPlayerType.PLAYER_TWO)
                    tutorialObject.holdableByPlayer = CoopTaskPlayerType.PLAYER_ONE;
                break;
            default:
                tutorialObject.holdableByPlayer = CoopTaskPlayerType.NONE;
                break;
        }
        tutorialObject.isEdited = true;
        var _holdableByPlayer = tutorialObject.holdableByPlayer;
        _repository.UpdateItem(tutorialObject);
        return new HoldableChangedEventArgs(_holdableByPlayer, tutorialObject.id);
    }

    public HoldableChangedEventArgs SetHoldableByPlayer(string objectId, CoopTaskPlayerType holdableByPlayer)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        tutorialObject.holdableByPlayer = holdableByPlayer;
        tutorialObject.isEdited = true;
        var _holdableByPlayer = tutorialObject.holdableByPlayer;
        _repository.UpdateItem(tutorialObject);
        return new HoldableChangedEventArgs(_holdableByPlayer, tutorialObject.id);
    }

    public IsConvexChangedEventArgs ToggleIsConvex(string objectId)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        tutorialObject.isConvex = !tutorialObject.isConvex;
        tutorialObject.isEdited = true;
        _repository.UpdateItem(tutorialObject);
        return new IsConvexChangedEventArgs(tutorialObject.isConvex, tutorialObject.id);
    }

    public IsConvexChangedEventArgs SetIsConvex(string objectId, bool isConvex)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        tutorialObject.isConvex = isConvex;
        tutorialObject.isEdited = true;
        _repository.UpdateItem(tutorialObject);
        return new IsConvexChangedEventArgs(tutorialObject.isConvex, tutorialObject.id);
    }

    public ProportionalScaleChangedEventArgs ToggleProportionalScale(string objectId)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        tutorialObject.proportionalScale = !tutorialObject.proportionalScale;
        tutorialObject.isEdited = true;
        _repository.UpdateItem(tutorialObject);
        return new ProportionalScaleChangedEventArgs(tutorialObject.proportionalScale, tutorialObject.id);
    }

    public ProportionalScaleChangedEventArgs SetProportionalScale(string objectId, bool proportionalScale)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        tutorialObject.proportionalScale = proportionalScale;
        tutorialObject.isEdited = true;
        _repository.UpdateItem(tutorialObject);
        return new ProportionalScaleChangedEventArgs(tutorialObject.proportionalScale, tutorialObject.id);
    }

    public bool GetProportionalScale(string objectId)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        return tutorialObject.proportionalScale;
    }

    public CoopTaskPlayerType GetHoldableByPlayer(string objectId)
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

    public TargetAreaColliderChangedEventArgs SetTargetAreas(string objectId, bool showTargetAreas)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        tutorialObject.showTargetAreas = showTargetAreas;
        var _showTargetAreas = tutorialObject.showTargetAreas;
        _repository.UpdateItem(tutorialObject);
        return new TargetAreaColliderChangedEventArgs(_showTargetAreas, tutorialObject.taskId, tutorialObject.id);
    }

    public bool GetShowTargetAreas()
    {
        var tutorialObject = _repository.GetItemsByFilter(item => item.isSelected).FirstOrDefault();
        return tutorialObject != null ? tutorialObject.showTargetAreas : false;
    }

    public TutorialObjectNameChangedEventArgs SetTutorialObjectName(string objectId, string name)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        tutorialObject.name = name;
        tutorialObject.isEdited = true;
        var _newName = tutorialObject.name;
        _repository.UpdateItem(tutorialObject);
        return new TutorialObjectNameChangedEventArgs(tutorialObject.id, _newName);
    }

    public TutorialObjectTagChangedEventArgs SetTutorialObjectTag(string objectId, string tag)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        tutorialObject.tagName = tag;
        tutorialObject.isEdited = true;
        var _newTag = tutorialObject.tagName;
        _repository.UpdateItem(tutorialObject);
        return new TutorialObjectTagChangedEventArgs(tutorialObject.id, _newTag);
    }

    public void SetTaskId(string taskId, string objectId)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        if (tutorialObject == null)
            return;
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

    public TransformChangedEventArgs SetTutorialObjectTransform(string objectId, Vector3 position, Vector3 rotation, Vector3 scale, Vector3 childScale)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        tutorialObject.position = new Vector3Data(position);
        tutorialObject.rotation = new Vector3Data(rotation);
        tutorialObject.scale = new Vector3Data(scale);
        tutorialObject.childScale = new Vector3Data(childScale);
        tutorialObject.isEdited = true;
        _repository.UpdateItem(tutorialObject);
        return new TransformChangedEventArgs(childScale, objectId);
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

    public List<TutorialObjectDto> GetDeletedTutorialObjects()
    {
        return _repositoryDeleted.GetItems();
    }
}