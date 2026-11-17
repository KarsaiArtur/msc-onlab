using System;
using System.Collections.Generic;
using System.Linq;

public class TutorialTaskService : ITutorialTaskService
{
    private Repository<TutorialTaskDto> _repository;
    private Repository<TutorialTaskDto> _repositoryDeleted;

    private TutorialTaskDto currentTaskDto;
    bool isCoop;
    CoopTaskPlayerType currentPlayerType;
    PartyRole currentPlayerRole;

    public TutorialTaskService(Repository<TutorialTaskDto> repository, Repository<TutorialTaskDto> repositoryDeleted)
    {
        _repository = repository;
        _repositoryDeleted = repositoryDeleted;
    }

    public void SetCoopSettings(bool isCoop, CoopTaskPlayerType taskPlayerType, PartyRole playerRole)
    {
        this.isCoop = isCoop;
        currentPlayerType = taskPlayerType;
        currentPlayerRole = playerRole;
    }

    public void ClearTutorialTasks()
    {
        currentTaskDto = null;
        _repository.ClearItems();
    }

    public void SetTutorialTasks(List<TutorialTaskDto> tutorialTasks)
    {
        currentTaskDto = null;
        _repository.ClearItems();
        _repository.AddItems(tutorialTasks);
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
        if (string.IsNullOrEmpty(id))
        {
            return new GetTutorialTaskAndIndexDto(0, 0, false, false, true, "", "", true, CoopTaskPlayerType.NONE);
        }

        var activeTasks = GetActiveTasksForPlayerType();

        var activeTask = _repository.GetItemById(id);
        var isTutorialCompleted = false;

        if (activeTasks == null || activeTasks.Count == 0)
        {
            isTutorialCompleted = true;
            activeTasks = _repository.GetItems().Where(item => item.isCompleted).ToList();
        }

        return new GetTutorialTaskAndIndexDto
        (
            activeTasks.FindIndex(item => item.id == id),
            activeTasks.Count,
            activeTask.isActive,
            activeTask.isReady,
            activeTask.isCompleted,
            activeTask.title,
            activeTask.description,
            isTutorialCompleted,
            activeTask.taskPlayerType
        );
    }

    public TutorialTaskDto GetCurrentTask()
    {
        if (currentTaskDto == null)
        {
            currentTaskDto = GetActiveTasksForPlayerType().FirstOrDefault();

            if (currentTaskDto == null)
            {
                currentTaskDto = _repository.GetItemsByFilter(item => item.isCompleted).FirstOrDefault();
            }
        }
        return currentTaskDto;
    }

    public void SetCurrentTask(string id)
    {
        if (!string.IsNullOrEmpty(id))
        {
             currentTaskDto = _repository.GetItemById(id);
        }
    }

    public void IncrementCurrentTask()
    {
        var activeTasks = GetActiveTasksForPlayerType();

        if (activeTasks != null && activeTasks.Count > 0)
        {
            var currentIndex = activeTasks.FindIndex(item => item.id == GetCurrentTask().id);
            currentTaskDto = activeTasks[(currentIndex + 1) % activeTasks.Count];
        }
    }

    List<TutorialTaskDto> GetActiveTasksForPlayerType()
    {
        List<TutorialTaskDto> activeTasks;
        if (!isCoop || currentPlayerRole == PartyRole.Teacher)
        {
            activeTasks = _repository.GetItems().Where(item => item.isActive).ToList();
        }
        else
        {
            activeTasks = _repository.GetItems().Where(item => item.isActive && item.taskPlayerType == currentPlayerType).ToList();
        }
        return activeTasks;
    }

    public List<string> GetActiveTaskIds()
    {
        var activeTasks = _repository.GetItems().Where(item => item.isActive).ToList();
        return activeTasks.Select(task => task.id).ToList();
    }

    public List<TutorialTaskDto> GetActiveTasks()
    {
        return _repository.GetItems().Where(item => item.isActive).ToList();
    }

    public List<TutorialTaskDto> GetCompletedTasks()
    {
        return _repository.GetItems().Where(item => item.isCompleted).ToList();
    }

    public string GetAdjacentTaskId(string id, int step)
    {
        var activeTasks = GetActiveTasksForPlayerType();
        if (activeTasks == null || activeTasks.Count == 0)
        {
            activeTasks = _repository.GetItems().Where(item => item.isCompleted).ToList();
        }
        var index = activeTasks.FindIndex(item => item.id == id);
        return activeTasks.ElementAtOrDefault((index + step) % activeTasks.Count)?.id;
    }

    public ActiveTaskChangedEventArgs ChangeActiveTask(string taskId)
    {
        List<string> newActiveTaskIds = new();

        if (taskId == null)
        {
            foreach (var task in _repository.GetItems())
            {
                if (task.isFirst)
                {
                    task.isActive = true;
                    _repository.UpdateItem(task);
                    newActiveTaskIds.Add(task.id);
                }
            }
        }
        else
        {
            var currentTask = _repository.GetItemById(taskId);
            currentTask.isCompleted = true;
            _repository.UpdateItem(currentTask);

            foreach (var task in _repository.GetItems())
            {
                if (currentTask.nextTaskIds.Contains(task.id) && !task.isCompleted)
                {
                    task.isActive = true;
                    _repository.UpdateItem(task);
                }
                else if (!(isCoop && currentTask.taskPlayerType != task.taskPlayerType))
                {
                    task.isActive = false;
                    _repository.UpdateItem(task);
                }
            }
        }

        newActiveTaskIds = _repository.GetItemsByFilter(item => item.isActive).Select(item => item.id).ToList();
        currentTaskDto = GetActiveTasksForPlayerType().FirstOrDefault();
        return new ActiveTaskChangedEventArgs(newActiveTaskIds, taskId);
    }

    public ActiveTaskChangedEventArgs SetActiveTask(List<string> taskIds, string prevTaskId)
    {
        if (prevTaskId != null)
        {
            var prevTask = _repository.GetItemById(prevTaskId);
            prevTask.isCompleted = true;
            _repository.UpdateItem(prevTask);
        }

        List<string> newActiveTaskIds = new();

        foreach (var task in _repository.GetItems())
        {
            if (taskIds.Contains(task.id))
            {
                task.isActive = true;
                _repository.UpdateItem(task);
                newActiveTaskIds.Add(task.id);
            }
            else if (taskIds != null)
            {
                task.isActive = false;
                _repository.UpdateItem(task);
            }
        }

        currentTaskDto = GetActiveTasksForPlayerType().FirstOrDefault();
        return new ActiveTaskChangedEventArgs(newActiveTaskIds, prevTaskId);
    }

    public TaskCompletionChangedEventArgs CheckTaskCompletion(string taskId, int objectsInside)
    {
        var task = _repository.GetItems().FirstOrDefault(item => item.id == taskId);
        if (task == null)
        {
            return new TaskCompletionChangedEventArgs(false, false, null);
        }

        var previousReadyStatus = task.isReady;
        var newReadyStatus = objectsInside == task.targetNumber;
        var hasReadyStatusChanged = previousReadyStatus != newReadyStatus;

        if (hasReadyStatusChanged)
        {
            task.isReady = newReadyStatus;
            _repository.UpdateItem(task);

            if (!isCoop || task.taskPlayerType == currentPlayerType)
            {
                currentTaskDto = task;
            }
        }

        return new TaskCompletionChangedEventArgs(hasReadyStatusChanged, newReadyStatus, task.id);
    }

    public TaskCompletionChangedEventArgs SetTaskCompletion(string taskId, bool isReady, bool isChanged)
    {
        var task = _repository.GetItemById(taskId);

        if (task == null)
        {
            return new TaskCompletionChangedEventArgs(false, false, null);
        }

        if (isChanged)
        {
            task.isReady = isReady;
            _repository.UpdateItem(task);

            if (!isCoop || task.taskPlayerType == currentPlayerType)
            {
                currentTaskDto = task;
            }
        }

        return new TaskCompletionChangedEventArgs(isChanged, isReady, task.id);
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

    public NextTaskIdsChangedEventArgs AddNextTaskId(string taskId, string nextTaskId)
    {
        var tutorialTask = _repository.GetItemById(taskId);

        if (isCoop && tutorialTask.taskPlayerType != CoopTaskPlayerType.NONE && !CheckTaskPlayerTypeCompatibility(nextTaskId, tutorialTask.taskPlayerType))
        {
            return new NextTaskIdsChangedEventArgs(tutorialTask.id, tutorialTask.nextTaskIds);
        }

        tutorialTask.nextTaskIds.Add(nextTaskId);
        tutorialTask.isEdited = true;
        _repository.UpdateItem(tutorialTask);

        if (tutorialTask.taskPlayerType != CoopTaskPlayerType.NONE)
            SetTaskPlayerTypeChain(nextTaskId, tutorialTask.taskPlayerType);

        return new NextTaskIdsChangedEventArgs(tutorialTask.id, tutorialTask.nextTaskIds);
    }

    bool CheckTaskPlayerTypeCompatibility(string taskId, CoopTaskPlayerType taskPlayerType)
    {
        var taskIds = new HashSet<string>();
        var taskIdsVisited = new HashSet<string>();
        taskIds.Add(taskId);
        while (taskIds.Count > 0)
        {
            var nextTaskId = taskIds.ElementAt(0);
            var nextTask = GetTutorialTaskById(nextTaskId);
            if (!(nextTask.taskPlayerType == taskPlayerType || nextTask.taskPlayerType == CoopTaskPlayerType.NONE))
            {
                return false;
            }

            taskIds.Remove(nextTaskId);
            taskIdsVisited.Add(nextTaskId);
            foreach (var id in nextTask.nextTaskIds)
            {
                if (!taskIdsVisited.Contains(id))
                {
                    taskIds.Add(id);
                }
            }
        }
        return true;
    }

    void SetTaskPlayerTypeChain(string taskId, CoopTaskPlayerType taskPlayerType)
    {
        var taskIds = new HashSet<string>();
        var taskIdsVisited = new HashSet<string>();
        taskIds.Add(taskId);
        while (taskIds.Count > 0)
        {
            var nextTaskId = taskIds.ElementAt(0);
            var nextTask = GetTutorialTaskById(nextTaskId);
            nextTask.taskPlayerType = taskPlayerType;
            nextTask.isEdited = true;
            _repository.UpdateItem(nextTask);

            taskIds.Remove(nextTaskId);
            taskIdsVisited.Add(nextTaskId);
            foreach (var id in nextTask.nextTaskIds)
            {
                if (!taskIdsVisited.Contains(id))
                {
                    taskIds.Add(id);
                }
            }
        }
    }

    void ResetTaskPlayerTypeChain()
    {
        foreach (var task in _repository.GetItems())
        {
            if (!task.isFirst)
            {
                task.taskPlayerType = CoopTaskPlayerType.NONE;
                task.isEdited = true;
                _repository.UpdateItem(task);
            }
        }

        var firstTasks = _repository.GetItems().Where(task => task.isFirst).ToList();
        foreach (var task in firstTasks)
        {
            SetTaskPlayerTypeChain(task.id, task.taskPlayerType);
        }
    }

    public NextTaskIdsChangedEventArgs RemoveNextTaskId(string taskId, string nextTaskId)
    {
        var tutorialTask = _repository.GetItemById(taskId);
        tutorialTask.nextTaskIds.Remove(nextTaskId);
        tutorialTask.isEdited = true;
        _repository.UpdateItem(tutorialTask);
        ResetTaskPlayerTypeChain();
        return new NextTaskIdsChangedEventArgs(tutorialTask.id, tutorialTask.nextTaskIds);
    }

    public NextTaskIdsChangedEventArgs SetNextTaskIds(string taskId, HashSet<string> nextTaskIds)
    {
        var tutorialTask = _repository.GetItemById(taskId);
        tutorialTask.nextTaskIds = nextTaskIds;
        tutorialTask.isEdited = true;
        _repository.UpdateItem(tutorialTask);
        ResetTaskPlayerTypeChain();
        return new NextTaskIdsChangedEventArgs(tutorialTask.id, tutorialTask.nextTaskIds);
    }

    public TaskIsFirstChangedEventArgs SetTutorialTaskIsFirst(string taskId, bool isFirst, CoopTaskPlayerType taskPlayerType)
    {
        var tutorialTask = _repository.GetItemById(taskId);

        if (isFirst && isCoop && !CheckTaskPlayerTypeCompatibility(taskId, taskPlayerType))
        {
            return new TaskIsFirstChangedEventArgs(tutorialTask.id, tutorialTask.isFirst, tutorialTask.taskPlayerType);
        }

        tutorialTask.isFirst = isFirst;
        tutorialTask.taskPlayerType = taskPlayerType;
        tutorialTask.isEdited = true;
        _repository.UpdateItem(tutorialTask);

        ResetTaskPlayerTypeChain();

        return new TaskIsFirstChangedEventArgs(tutorialTask.id, isFirst, taskPlayerType);
    }

    public List<TutorialTaskDto> GetEditedTutorialTasks()
    {
        var editedTutorialTasks = _repository.GetItemsByFilter(item => item.isEdited == true).ToArray();
        return new List<TutorialTaskDto>(editedTutorialTasks);
    }

    public List<TutorialTaskDto> GetDeletedTutorialTasks()
    {
        return _repositoryDeleted.GetItems();
    }
}