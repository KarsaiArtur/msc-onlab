using System;
using System.Collections.Generic;
using System.Linq;

public class TutorialTaskService : ITutorialTaskService
{
    private Repository<TutorialTaskDto> _repository;
    private Repository<TutorialTaskDto> _repositoryDeleted;

    public TutorialTaskService(Repository<TutorialTaskDto> repository, Repository<TutorialTaskDto> repositoryDeleted)
    {
        _repository = repository;
        _repositoryDeleted = repositoryDeleted;
    }

    public TutorialTaskAddedEventArgs AddTutorialTask(TutorialTaskDto tutorialTaskData)
    {
        _repository.AddItem(tutorialTaskData);
        var isFirst = _repository.GetItems().Count == 1;
        return new TutorialTaskAddedEventArgs(tutorialTaskData, isFirst);
    }

    public List<TutorialTaskAddedEventArgs> AddTutorialTasks(List<TutorialTaskDto> tutorialTaskData)
    {
        var newValues = new List<TutorialTaskAddedEventArgs>();
        foreach (var data in tutorialTaskData)
        {
            var newValue = AddTutorialTask(data);
            newValues.Add(newValue);
        }
        return newValues;
    }

    public TutorialTaskRemovedEventArgs RemoveTutorialTask(string id)
    {
        var tutorialTask = _repository.GetItemById(id);

        if (tutorialTask == null)
            return new TutorialTaskRemovedEventArgs(id, null, null, null);

        _repository.DeleteItemById(id);
        if (tutorialTask.isNew == false)
        {
            _repositoryDeleted.AddItem(tutorialTask);
        }

        var tutorialTasks = _repository.GetItems();
        string firstTaskID = tutorialTasks.Count > 0 ? tutorialTasks[0].id : null;
        string lastTaskID = tutorialTasks.Count > 0 ? tutorialTasks[tutorialTasks.Count - 1].id : null;
        return new TutorialTaskRemovedEventArgs(id, tutorialTask.objectId, firstTaskID, lastTaskID);
    }

    public TutorialTaskRemovedEventArgs RemoveTutorialTaskByObjectId(string objectId)
    {
        var tutorialTask = _repository.GetItemsByFilter(item => item.objectId == objectId).FirstOrDefault();
        if (tutorialTask == null)
        {
            return new TutorialTaskRemovedEventArgs(null, objectId, null, null);
        }
        _repository.DeleteItemById(tutorialTask.id);
        if (tutorialTask.isNew == false)
        {
            _repositoryDeleted.AddItem(tutorialTask);
        }

        var tutorialTasks = _repository.GetItems();
        string firstTaskID = tutorialTasks.Count > 0 ? tutorialTasks[0].id : null;
        string lastTaskID = tutorialTasks.Count > 0 ? tutorialTasks[tutorialTasks.Count - 1].id : null;
        return new TutorialTaskRemovedEventArgs(tutorialTask.id, tutorialTask.objectId, firstTaskID, lastTaskID);
    }

    public TutorialTaskMovedEventArgs MoveTutorialTask(string id, bool isUp)
    {
        ///TODO with order attribute
        var tutorialTasks = _repository.GetItems();

        TutorialTaskDto task1 = null;
        TutorialTaskDto task2 = null;

        for(int i = 0; i < tutorialTasks.Count; i++)
        {
            if (tutorialTasks[i].id == id)
            {
                if (isUp && i == 0 || !isUp && i == tutorialTasks.Count - 1) return new TutorialTaskMovedEventArgs(null, null, null, null);

                var targetIndex = isUp ? i - 1 : i + 1;
                task1 = tutorialTasks[targetIndex];
                task2 = tutorialTasks[i];
                tutorialTasks[targetIndex] = task2;
                tutorialTasks[i] = task1;
                break;
            }
        }
        string firstTaskID = tutorialTasks.Count > 0 ? tutorialTasks[0].id : null;
        string lastTaskID = tutorialTasks.Count > 0 ? tutorialTasks[tutorialTasks.Count - 1].id : null;

        return new TutorialTaskMovedEventArgs(task1, task2, firstTaskID, lastTaskID);
    }

    public List<TutorialTaskDto> GetAllTutorialTasks()
    {
        return _repository.GetItems();
    }

    public TutorialTaskDto GetTutorialTaskById(string id)
    {
        return _repository.GetItemById(id);
    }

    public GetTutorialTaskAndIndexDto GetTutorialTaskAndIndex(string id)
    {
        var activeTask = _repository.GetItemById(id);

        return new GetTutorialTaskAndIndexDto
        (
            _repository.GetItems().FindIndex(item => item.id == id),
            _repository.GetItems().Count,
            activeTask.isActive,
            activeTask.isCompleted,
            activeTask.title,
            activeTask.description
        );
    }

    public string GetActiveTaskId()
    {
        var activeTask = _repository.GetItems().FirstOrDefault(item => item.isActive);
        return activeTask?.id;
    }

    public string GetAdjacentTaskId(string id, int step)
    {
        var index = _repository.GetItems().FindIndex(item => item.id == id);
        return _repository.GetItems().ElementAtOrDefault(index + step)?.id;
    }

    public ActiveTaskChangedEventArgs ChangeActiveTask()
    {
        foreach (var task in _repository.GetItems())
        {
            if (task.isCompleted)
            {
                task.isActive = false;
                _repository.UpdateItem(task);
            }
            else
            {
                task.isActive = true;
                _repository.UpdateItem(task);
                return new ActiveTaskChangedEventArgs(task.id, task.detectMode);
            }
        }
        return new ActiveTaskChangedEventArgs(null, DetectMode.DETECT_OBJECTS);
    }

    public ActiveTaskChangedEventArgs SetActiveTask(string taskId)
    {
        foreach (var task in _repository.GetItems())
        {
            if (task.id != taskId)
            {
                task.isActive = false;
                _repository.UpdateItem(task);
            }
            else if (taskId != null)
            {
                task.isActive = true;
                _repository.UpdateItem(task);
                return new ActiveTaskChangedEventArgs(task.id, task.detectMode);
            }
        }
        return new ActiveTaskChangedEventArgs(null, DetectMode.DETECT_OBJECTS);
    }

    public void SetStartingObjectsInside(int objectsInside, string taskId)
    {
        _repository.UpdateByFilter(item =>
        {
            if (item.id == taskId)
            {
                item.startingObjectsInside = objectsInside;
            }
            return item;
        });
    }

    public TaskCompletionChangedEventArgs CheckTaskCompletion(int objectsInside)
    {
        var task = _repository.GetItems().FirstOrDefault(item => item.isActive);
        if (task == null)
        {
            return new TaskCompletionChangedEventArgs(false, false);
        }

        int currentnumber = objectsInside;
        if (task.objectDetectMode == ObjectDetectMode.TAKE_AWAY_OBJECTS && task.detectMode == DetectMode.DETECT_OBJECTS)
        {
            currentnumber = task.startingObjectsInside - objectsInside;
        }
        
        var previousCompletionStatus = task.isCompleted;
        var newCompletionStatus = currentnumber == task.targetNumber;

        //ideiglenes
        if (task.objectDetectMode == ObjectDetectMode.PUT_IN_OBJECTS && task.detectMode == DetectMode.DETECT_PLAYERS)
        {
            newCompletionStatus = currentnumber == 1;
        }

        var hasCompletionStatusChanged = previousCompletionStatus != newCompletionStatus;
        if (hasCompletionStatusChanged)
        {
            task.isCompleted = newCompletionStatus;
            _repository.UpdateItem(task);
        }

        return new TaskCompletionChangedEventArgs(hasCompletionStatusChanged, newCompletionStatus);
    }

    public TaskCompletionChangedEventArgs SetTaskCompletion(bool isCompleted, bool isChanged)
    {
        var task = _repository.GetItems().FirstOrDefault(item => item.isActive);

        if (task == null)
        {
            return new TaskCompletionChangedEventArgs(false, false);
        }

        if (isChanged)
        {
            task.isCompleted = isCompleted;
            _repository.UpdateItem(task);
        }

        return new TaskCompletionChangedEventArgs(isChanged, isCompleted);
    }

    public void ClearTutorialTasks()
    {
        _repository.ClearItems();
    }

    public void SetTutorialTasks(List<TutorialTaskDto> tutorialTasks)
    {
        _repository.ClearItems();
        _repository.AddItems(tutorialTasks);
    }

    public DetectModeChangedEventArgs ToggleDetectMode(string taskId)
    {
        var tutorialTask = _repository.GetItemById(taskId);
        tutorialTask.isEdited = true;
        tutorialTask.detectMode = tutorialTask.detectMode == DetectMode.DETECT_OBJECTS ? DetectMode.DETECT_PLAYERS : DetectMode.DETECT_OBJECTS;
        var _detectMode = tutorialTask.detectMode;
        _repository.UpdateItem(tutorialTask);
        return new DetectModeChangedEventArgs(_detectMode, tutorialTask.id);
    }

    public DetectModeChangedEventArgs SetDetectMode(string taskId, DetectMode detectMode)
    {
        var tutorialTask = _repository.GetItemById(taskId);
        tutorialTask.isEdited = true;
        tutorialTask.detectMode = detectMode;
        _repository.UpdateItem(tutorialTask);
        return new DetectModeChangedEventArgs(tutorialTask.detectMode, tutorialTask.id);
    }

    public ObjectDetectModeChangedEventArgs ToggleObjectDetectMode(string taskId)
    {
        var tutorialTask = _repository.GetItemById(taskId);
        tutorialTask.isEdited = true;
        tutorialTask.objectDetectMode = tutorialTask.objectDetectMode == ObjectDetectMode.PUT_IN_OBJECTS ? ObjectDetectMode.TAKE_AWAY_OBJECTS : ObjectDetectMode.PUT_IN_OBJECTS;
        var _objectDetectMode = tutorialTask.objectDetectMode;
        _repository.UpdateItem(tutorialTask);
        return new ObjectDetectModeChangedEventArgs(_objectDetectMode, tutorialTask.id);
    }

    public ObjectDetectModeChangedEventArgs SetObjectDetectMode(string taskId, ObjectDetectMode objectDetectMode)
    {
        var tutorialTask = _repository.GetItemById(taskId);
        tutorialTask.isEdited = true;
        tutorialTask.objectDetectMode = objectDetectMode;
        _repository.UpdateItem(tutorialTask);
        return new ObjectDetectModeChangedEventArgs(tutorialTask.objectDetectMode, tutorialTask.id);
    }

    public CollisionDetectModeChangedEventArgs ToggleCollisionDetectMode(string taskId)
    {
        var tutorialTask = _repository.GetItemById(taskId);
        tutorialTask.isEdited = true;
        tutorialTask.collisionDetectMode = tutorialTask.collisionDetectMode == CollisionDetectMode.COLLIDE ? CollisionDetectMode.FULLY_INSIDE : CollisionDetectMode.COLLIDE;
        _repository.UpdateItem(tutorialTask);
        return new CollisionDetectModeChangedEventArgs(tutorialTask.collisionDetectMode, tutorialTask.id);
    }

    public CollisionDetectModeChangedEventArgs SetCollisionDetectMode(string taskId, CollisionDetectMode collisionDetectMode)
    {
        var tutorialTask = _repository.GetItemById(taskId);
        tutorialTask.isEdited = true;
        tutorialTask.collisionDetectMode = collisionDetectMode;
        _repository.UpdateItem(tutorialTask);
        return new CollisionDetectModeChangedEventArgs(tutorialTask.collisionDetectMode, tutorialTask.id);
    }

    public TargetNumberChangedEventArgs ChangeTargetNumber(string taskId, bool increment)
    {
        var tutorialTask = _repository.GetItemById(taskId);
        tutorialTask.isEdited = true;
        tutorialTask.targetNumber = increment ? tutorialTask.targetNumber + 1 : Math.Max(0, tutorialTask.targetNumber - 1);
        var _targetNumber = tutorialTask.targetNumber;
        _repository.UpdateItem(tutorialTask);
        return new TargetNumberChangedEventArgs(_targetNumber, tutorialTask.id);
    }

    public TargetNumberChangedEventArgs SetTargetNumber(string taskId, int targetNumber)
    {
        var tutorialTask = _repository.GetItemById(taskId);
        tutorialTask.isEdited = true;
        tutorialTask.targetNumber = targetNumber;
        _repository.UpdateItem(tutorialTask);
        return new TargetNumberChangedEventArgs(tutorialTask.targetNumber, tutorialTask.id);
    }

    public TutorialTaskNameChangedEventArgs SetTutorialTaskName(string taskId, string name)
    {
        var tutorialTask = _repository.GetItemById(taskId);
        tutorialTask.isEdited = true;
        tutorialTask.title = name;
        var _newName = tutorialTask.title;
        _repository.UpdateItem(tutorialTask);
        return new TutorialTaskNameChangedEventArgs(tutorialTask.id, _newName);
    }

    public TutorialTaskTagChangedEventArgs SetTutorialTaskTag(string taskId, string tagName)
    {
        var tutorialTask = _repository.GetItemById(taskId);
        tutorialTask.tagName = tagName;
        tutorialTask.isEdited = true;
        var _newTag = tutorialTask.tagName;
        _repository.UpdateItem(tutorialTask);
        return new TutorialTaskTagChangedEventArgs(tutorialTask.id, _newTag);
    }

    public TutorialTaskDescriptionChangedEventArgs SetTutorialTaskDescription(string taskId, string description)
    {
        var tutorialTask = _repository.GetItemById(taskId);
        tutorialTask.description = description;
        tutorialTask.isEdited = true;
        var _newDescription = tutorialTask.description;
        _repository.UpdateItem(tutorialTask);
        return new TutorialTaskDescriptionChangedEventArgs(tutorialTask.id, _newDescription);
    }

    public List<TutorialTaskDto> GetEditedTutorialTasks()
    {
        var editedTutorialTasks = _repository.GetItemsByFilter(item => item.isEdited == true).ToArray();
        return new List<TutorialTaskDto>(editedTutorialTasks);
    }
}