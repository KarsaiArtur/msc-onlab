
using System.Linq;
using UnityEngine;

public class TutorialObjectService : ITutorialObjectService
{
    private Repository<TutorialObjectData> _repository;

    public TutorialObjectService(Repository<TutorialObjectData> repository)
    {
        _repository = repository;
    }

    public GravityChangedEventArgs ToggleGravity()
    {
        var tutorialObject = _repository.GetItemsByFilter(item => item.isSelected).FirstOrDefault();
        tutorialObject.useGravity = !tutorialObject.useGravity;
        var _useGravity = tutorialObject.useGravity;
        _repository.UpdateItem(tutorialObject);
        return new GravityChangedEventArgs(_useGravity, tutorialObject.Id);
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
        var _usePhaseTrough = tutorialObject.phaseThrough;
        _repository.UpdateItem(tutorialObject);
        return new PhaseThroughChangedEventArgs(_usePhaseTrough, tutorialObject.Id);
    }

    public bool GetTogglePhaseTrough(string objectId)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        return tutorialObject.phaseThrough;
    }

    public void AddTutorialObject(TutorialObjectData tutorialObjectData)
    {
        _repository.AddItem(tutorialObjectData);
    }

    public void RemoveTutorialObject(string id)
    {
        _repository.DeleteItemById(id);
    }

    public LockedChangedEventArgs ToggleLocked()
    {
        var tutorialObject = _repository.GetItemsByFilter(item => item.isSelected).FirstOrDefault();
        tutorialObject.isLocked = !tutorialObject.isLocked;
        var _isLocked = tutorialObject.isLocked;
        _repository.UpdateItem(tutorialObject);
        return new LockedChangedEventArgs(_isLocked, tutorialObject.Id);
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
        var _holdableByPlayer = tutorialObject.holdableByPlayer;
        _repository.UpdateItem(tutorialObject);
        return new HoldableChangedEventArgs(_holdableByPlayer, tutorialObject.Id);
    }

    public bool GetHoldableByPlayer(string objectId)
    {
        var tutorialObject = _repository.GetItemById(objectId);
        return tutorialObject.holdableByPlayer;
    }
}