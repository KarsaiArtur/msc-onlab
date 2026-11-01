using System;
using System.Collections.Generic;
using UnityEngine;

public class TutorialTaskPresenter : MonoBehaviour
{
    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }
    
    private AddTutorialTaskUsecase _addTutorialTaskUsecase;
    private RemoveTutorialTaskUsecase _removeTutorialTaskUsecase;
    private MoveTutorialTaskUsecase _moveTutorialTaskUsecase;
    private GetTutorialTaskUsecase _getTutorialTaskUsecase;
    private SetActiveTaskUsecase _setActiveTaskUsecase;
    private CheckTaskCompletionUsecase _checkTaskCompletionUsecase;
    private ToggleDetectModeUsecase _toggleDetectModeUsecase;
    private ToggleCollisionDetectModeUsecase _toggleCollisionDetectModeUsecase;
    private ChangeTargetNumberUsecase _changeTargetNumberUsecase;
    private SetTutorialTaskNameUsecase _setTutorialTaskNameUsecase;
    private SetTutorialTaskTagUsecase _setTutorialTaskTagUsecase;
    private SetTutorialTaskDescriptionUsecase _setTutorialTaskDescriptionUsecase;
    private AddNextTaskIdUsecase _addNextTaskIdUsecase;
    private SetTutorialTaskIsFirstUsecase _setTutorialTaskIsFirstUsecase;

    public void SetUsecases(
        AddTutorialTaskUsecase addUsecase,
        RemoveTutorialTaskUsecase removeTutorialTaskUsecase,
        MoveTutorialTaskUsecase moveTutorialTaskUsecase,
        GetTutorialTaskUsecase getTutorialTaskUsecase,
        SetActiveTaskUsecase setActiveTaskUsecase,
        CheckTaskCompletionUsecase checkTaskCompletionUsecase,
        ToggleDetectModeUsecase toggleDetectModeUsecase,
        ToggleCollisionDetectModeUsecase toggleCollisionDetectModeUsecase,
        ChangeTargetNumberUsecase changeTargetNumberUsecase,
        SetTutorialTaskNameUsecase setTutorialTaskNameUsecase,
        SetTutorialTaskTagUsecase setTutorialTaskTagUsecase,
        SetTutorialTaskDescriptionUsecase setTutorialTaskDescriptionUsecase,
        AddNextTaskIdUsecase addNextTaskIdUsecase,
        SetTutorialTaskIsFirstUsecase setTutorialTaskIsFirstUsecase
    ) {
        _addTutorialTaskUsecase = addUsecase;
        _removeTutorialTaskUsecase = removeTutorialTaskUsecase;
        _moveTutorialTaskUsecase = moveTutorialTaskUsecase;
        _getTutorialTaskUsecase = getTutorialTaskUsecase;
        _setActiveTaskUsecase = setActiveTaskUsecase;
        _checkTaskCompletionUsecase = checkTaskCompletionUsecase;
        _toggleDetectModeUsecase = toggleDetectModeUsecase;
        _toggleCollisionDetectModeUsecase = toggleCollisionDetectModeUsecase;
        _changeTargetNumberUsecase = changeTargetNumberUsecase;
        _setTutorialTaskNameUsecase = setTutorialTaskNameUsecase;
        _setTutorialTaskTagUsecase = setTutorialTaskTagUsecase;
        _setTutorialTaskDescriptionUsecase = setTutorialTaskDescriptionUsecase;
        _addNextTaskIdUsecase = addNextTaskIdUsecase;
        _setTutorialTaskIsFirstUsecase = setTutorialTaskIsFirstUsecase;
    }

    public void CreateTutorialTask(string taskId, string objectId, string tutorialId, string objectName)
    {
        var tutorialTask = new TutorialTaskDto
        (
            taskId,
            tutorialId,
            objectId,
            objectName + " task",
            "Task Description",
            "",
            0,
            DetectMode.DETECT_OBJECTS,
            CollisionDetectMode.COLLIDE,
            new HashSet<string>(),
            false,
            CoopTaskPlayerType.NONE,
            true,
            true
        );

        AddTutorialTask(tutorialTask);
    }

    public void AddTutorialTask(TutorialTaskDto tutorialTask)
    {
        _addTutorialTaskUsecase.AddTutorialTask(tutorialTask);
    }

    public void AddTutorialTasks(List<TutorialTaskDto> tutorialTasks, bool isCoop)
    {
        _addTutorialTaskUsecase.AddTutorialTasks(tutorialTasks, isCoop);
    }

    public void RemoveTutorialTask(string taskId)
    {
        _removeTutorialTaskUsecase.RemoveTutorialTask(taskId);
    }

    public void RemoveTutorialTaskByObjectId(string objectId)
    {
        _removeTutorialTaskUsecase.RemoveTutorialTaskByObjectId(objectId);
    }

    public void MoveTutorialTask(string taskId, bool isUp)
    {
        _moveTutorialTaskUsecase.MoveTutorialTask(taskId, isUp);
    }

    public List<TutorialTaskDto> GetAllTutorialTasks()
    {
        return _getTutorialTaskUsecase.GetAllTutorialTasks();
    }

    public TutorialTaskDto GetTutorialTaskById(string taskId)
    {
        return _getTutorialTaskUsecase.GetTutorialTaskById(taskId);
    }

    public GetTutorialTaskAndIndexDto GetTutorialTaskAndIndex(string id)
    {
        return _getTutorialTaskUsecase.GetTutorialTaskAndIndex(id);
    }

    public TutorialTaskDto GetCurrentTask()
    {
        return _getTutorialTaskUsecase.GetCurrentTask();
    }
    
    public void SetCurrentTask(string id)
    {
        _getTutorialTaskUsecase.SetCurrentTask(id);
    }

    public void IncrementCurrentTask()
    {
        _getTutorialTaskUsecase.IncrementCurrentTask();
    }

    public List<string> GetActiveTaskIds()
    {
        return _getTutorialTaskUsecase.GetActiveTaskIds();
    }

    public List<TutorialTaskDto> GetActiveTasks()
    {
        return _getTutorialTaskUsecase.GetActiveTasks();
    }
    
    public List<TutorialTaskDto> GetCompletedTasks()
    {
        return _getTutorialTaskUsecase.GetCompletedTasks();
    }

    public string GetAdjacentTaskId(string id, int step)
    {
        return _getTutorialTaskUsecase.GetAdjacentTaskId(id, step);
    }

    public void ChangeActiveTask(string taskId)
    {
        _setActiveTaskUsecase.ChangeActiveTask(taskId);
    }

    public void SetActiveTask(List<string> taskIds, string prevTaskId)
    {
        _setActiveTaskUsecase.SetActiveTask(taskIds, prevTaskId);
    }

    public void CheckTaskCompletion(string taskId, int objectsInside)
    {
        _checkTaskCompletionUsecase.CheckTaskCompletion(taskId, objectsInside);
    }

    public void SetTaskCompletion(string taskId, bool isReady, bool isChanged)
    {
        _checkTaskCompletionUsecase.SetTaskCompletion(taskId, isReady, isChanged);
    }

    public void ClearTutorialTasks()
    {
        _removeTutorialTaskUsecase.ClearTutorialTasks();
    }

    public void ToggleDetectMode(string taskId)
    {
        _toggleDetectModeUsecase.ToggleDetectMode(taskId);
    }

    public void SetDetectMode(string taskId, DetectMode detectMode)
    {
        _toggleDetectModeUsecase.SetDetectMode(taskId, detectMode);
    }

    public void ToggleCollisionDetectMode(string taskId)
    {
        _toggleCollisionDetectModeUsecase.ToggleCollisionDetectMode(taskId);
    }

    public void SetCollisionDetectMode(string taskId, CollisionDetectMode collisionDetectMode)
    {
        _toggleCollisionDetectModeUsecase.SetCollisionDetectMode(taskId, collisionDetectMode);
    }

    public void ChangeTargetNumber(string taskId, bool increment)
    {
        _changeTargetNumberUsecase.ChangeTargetNumber(taskId, increment);
    }

    public void SetTargetNumber(string taskId, int targetNumber)
    {
        _changeTargetNumberUsecase.SetTargetNumber(taskId, targetNumber);
    }

    public void SetTutorialTaskName(string taskId, string name)
    {
        _setTutorialTaskNameUsecase.SetTutorialTaskName(taskId, name);
    }

    public void SetTutorialTaskTag(string taskId, string tagName)
    {
        _setTutorialTaskTagUsecase.SetTutorialTaskTag(taskId, tagName);
    }

    public void SetTutorialTaskDescription(string taskId, string description)
    {
        _setTutorialTaskDescriptionUsecase.SetTutorialTaskDescription(taskId, description);
    }

    public List<TutorialTaskDto> GetEditedTutorialTasks()
    {
        return _getTutorialTaskUsecase.GetEditedTutorialTasks();
    }

    public void AddNextTaskId(string taskId, string nextTaskId)
    {
        _addNextTaskIdUsecase.AddNextTaskId(taskId, nextTaskId);
    }
    
    public void RemoveNextTaskId(string taskId, string nextTaskId)
    {
        _addNextTaskIdUsecase.RemoveNextTaskId(taskId, nextTaskId);
    }

    public void SetNextTaskIds(string taskId, HashSet<string> nextTaskIds)
    {
        _addNextTaskIdUsecase.SetNextTaskIds(taskId, nextTaskIds);
    }

    public void SetTutorialTaskIsFirst(string taskId, bool isFirst, CoopTaskPlayerType taskPlayerType)
    {
        _setTutorialTaskIsFirstUsecase.SetTutorialTaskIsFirst(taskId, isFirst, taskPlayerType);
    }

    //Add Listeners
    public void AddListenerOnAdded(Action<TutorialTaskAddedEventArgs> listener)
    {
        _addTutorialTaskUsecase.OnChange(listener);
    }

    public void AddListenerOnRemoved(Action<TutorialTaskRemovedEventArgs> listener)
    {
        _removeTutorialTaskUsecase.OnChange(listener);
    }

    public void AddListenerOnMoved(Action<TutorialTaskMovedEventArgs> listener)
    {
        _moveTutorialTaskUsecase.OnChange(listener);
    }

    public void AddListenerOnTaskCompletionChanged(Action<TaskCompletionChangedEventArgs> listener)
    {
        _checkTaskCompletionUsecase.OnChange(listener);
    }

    public void AddListenerOnActiveTaskChanged(Action<ActiveTaskChangedEventArgs> listener)
    {
        _setActiveTaskUsecase.OnChange(listener);
    }

    public void AddListenerOnDetectModeChanged(Action<DetectModeChangedEventArgs> listener)
    {
        _toggleDetectModeUsecase.OnChange(listener);
    }

    public void AddListenerOnCollisionDetectModeChanged(Action<CollisionDetectModeChangedEventArgs> listener)
    {
        _toggleCollisionDetectModeUsecase.OnChange(listener);
    }

    public void AddListenerOnTargetNumberChanged(Action<TargetNumberChangedEventArgs> listener)
    {
        _changeTargetNumberUsecase.OnChange(listener);
    }

    public void AddListenerOnTutorialTaskNameChanged(Action<TutorialTaskNameChangedEventArgs> listener)
    {
        _setTutorialTaskNameUsecase.OnChange(listener);
    }

    public void AddListenerOnTutorialTaskTagChanged(Action<TutorialTaskTagChangedEventArgs> listener)
    {
        _setTutorialTaskTagUsecase.OnChange(listener);
    }

    public void AddListenerOnTutorialTaskDescriptionChanged(Action<TutorialTaskDescriptionChangedEventArgs> listener)
    {
        _setTutorialTaskDescriptionUsecase.OnChange(listener);
    }
    
    public void AddListenerOnNextTaskIdsChanged(Action<NextTaskIdsChangedEventArgs> listener)
    {
        _addNextTaskIdUsecase.OnChange(listener);
    }

    public void AddListenerOnTutorialTaskIsFirstChanged(Action<TaskIsFirstChangedEventArgs> listener)
    {
        _setTutorialTaskIsFirstUsecase.OnChange(listener);
    }

    //Remove Listeners
    public void RemoveListenerOnAdded(Action<TutorialTaskAddedEventArgs> listener)
    {
        _addTutorialTaskUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnRemoved(Action<TutorialTaskRemovedEventArgs> listener)
    {
        _removeTutorialTaskUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnMoved(Action<TutorialTaskMovedEventArgs> listener)
    {
        _moveTutorialTaskUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnTaskCompletionChanged(Action<TaskCompletionChangedEventArgs> listener)
    {
        _checkTaskCompletionUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnActiveTaskChanged(Action<ActiveTaskChangedEventArgs> listener)
    {
        _setActiveTaskUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnDetectModeChanged(Action<DetectModeChangedEventArgs> listener)
    {
        _toggleDetectModeUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnCollisionDetectModeChanged(Action<CollisionDetectModeChangedEventArgs> listener)
    {
        _toggleCollisionDetectModeUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnTargetNumberChanged(Action<TargetNumberChangedEventArgs> listener)
    {
        _changeTargetNumberUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnTutorialTaskNameChanged(Action<TutorialTaskNameChangedEventArgs> listener)
    {
        _setTutorialTaskNameUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnTutorialTaskTagChanged(Action<TutorialTaskTagChangedEventArgs> listener)
    {
        _setTutorialTaskTagUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnTutorialTaskDescriptionChanged(Action<TutorialTaskDescriptionChangedEventArgs> listener)
    {
        _setTutorialTaskDescriptionUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnNextTaskIdsChanged(Action<NextTaskIdsChangedEventArgs> listener)
    {
        _addNextTaskIdUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnTutorialTaskIsFirstChanged(Action<TaskIsFirstChangedEventArgs> listener)
    {
        _setTutorialTaskIsFirstUsecase.RemoveListener(listener);
    }
}