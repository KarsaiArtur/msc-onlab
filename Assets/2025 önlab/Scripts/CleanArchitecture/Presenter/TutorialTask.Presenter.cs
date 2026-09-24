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
    private SetStartingObjectsInsideUsecase _setStartingObjectsInsideUsecase;
    private CheckTaskCompletionUsecase _checkTaskCompletionUsecase;
    private ToggleDetectModeUsecase _toggleDetectModeUsecase;
    private ToggleObjectDetectModeUsecase _toggleObjectDetectModeUsecase;
    private ToggleCollisionDetectModeUsecase _toggleCollisionDetectModeUsecase;
    private ChangeTargetNumberUsecase _changeTargetNumberUsecase;
    private SetTutorialTaskNameUsecase _setTutorialTaskNameUsecase;
    private SetTutorialTaskTagUsecase _setTutorialTaskTagUsecase;
    private SetTutorialTaskDescriptionUsecase _setTutorialTaskDescriptionUsecase;

    public void SetUsecases(
        AddTutorialTaskUsecase addUsecase,
        RemoveTutorialTaskUsecase removeTutorialTaskUsecase,
        MoveTutorialTaskUsecase moveTutorialTaskUsecase,
        GetTutorialTaskUsecase getTutorialTaskUsecase,
        SetActiveTaskUsecase setActiveTaskUsecase,
        SetStartingObjectsInsideUsecase setStartingObjectsInsideUsecase,
        CheckTaskCompletionUsecase checkTaskCompletionUsecase,
        ToggleDetectModeUsecase toggleDetectModeUsecase,
        ToggleObjectDetectModeUsecase toggleObjectDetectModeUsecase,
        ToggleCollisionDetectModeUsecase toggleCollisionDetectModeUsecase,
        ChangeTargetNumberUsecase changeTargetNumberUsecase,
        SetTutorialTaskNameUsecase setTutorialTaskNameUsecase,
        SetTutorialTaskTagUsecase setTutorialTaskTagUsecase,
        SetTutorialTaskDescriptionUsecase setTutorialTaskDescriptionUsecase
    ) {
        _addTutorialTaskUsecase = addUsecase;
        _removeTutorialTaskUsecase = removeTutorialTaskUsecase;
        _moveTutorialTaskUsecase = moveTutorialTaskUsecase;
        _getTutorialTaskUsecase = getTutorialTaskUsecase;
        _setActiveTaskUsecase = setActiveTaskUsecase;
        _setStartingObjectsInsideUsecase = setStartingObjectsInsideUsecase;
        _checkTaskCompletionUsecase = checkTaskCompletionUsecase;
        _toggleDetectModeUsecase = toggleDetectModeUsecase;
        _toggleObjectDetectModeUsecase = toggleObjectDetectModeUsecase;
        _toggleCollisionDetectModeUsecase = toggleCollisionDetectModeUsecase;
        _changeTargetNumberUsecase = changeTargetNumberUsecase;
        _setTutorialTaskNameUsecase = setTutorialTaskNameUsecase;
        _setTutorialTaskTagUsecase = setTutorialTaskTagUsecase;
        _setTutorialTaskDescriptionUsecase = setTutorialTaskDescriptionUsecase;
    }

    public void CreateTutorialTask(string taskId, string objectId, string tutorialId)
    {
        var tutorialTask = new TutorialTaskDto
        (
            taskId,
            tutorialId,
            objectId,
            DateTime.Now.ToString(),
            "Task Description",
            "",
            0,
            DetectMode.DETECT_OBJECTS,
            ObjectDetectMode.PUT_IN_OBJECTS,
            CollisionDetectMode.COLLIDE,
            true,
            true
        );

        AddTutorialTask(tutorialTask);
    }

    public void AddTutorialTask(TutorialTaskDto tutorialTask)
    {
        _addTutorialTaskUsecase.AddTutorialTask(tutorialTask);
    }

    public void AddTutorialTasks(List<TutorialTaskDto> tutorialTasks)
    {
        _addTutorialTaskUsecase.AddTutorialTasks(tutorialTasks);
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

    public string GetActiveTaskId()
    {
        return _getTutorialTaskUsecase.GetActiveTaskId();
    }

    public string GetAdjacentTaskId(string id, int step)
    {
        return _getTutorialTaskUsecase.GetAdjacentTaskId(id, step);
    }

    public void ChangeActiveTask()
    {
        _setActiveTaskUsecase.ChangeActiveTask();
    }

    public void SetActiveTask(string taskId)
    {
        _setActiveTaskUsecase.SetActiveTask(taskId);
    }

    public void SetStartingObjectsInside(int startingObjectsInside, string taskId)
    {
        _setStartingObjectsInsideUsecase.SetStartingObjectsInside(startingObjectsInside, taskId);
    }

    public void CheckTaskCompletion(int objectsInside)
    {
        _checkTaskCompletionUsecase.CheckTaskCompletion(objectsInside);
    }

    public void SetTaskCompletion(bool isCompleted, bool isChanged)
    {
        _checkTaskCompletionUsecase.SetTaskCompletion(isCompleted, isChanged);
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

    public void ToggleObjectDetectMode(string taskId)
    {
        _toggleObjectDetectModeUsecase.ToggleObjectDetectMode(taskId);
    }

    public void SetObjectDetectMode(string taskId, ObjectDetectMode objectDetectMode)
    {
        _toggleObjectDetectModeUsecase.SetObjectDetectMode(taskId, objectDetectMode);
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

    public void AddListenerOnObjectDetectModeChanged(Action<ObjectDetectModeChangedEventArgs> listener)
    {
        _toggleObjectDetectModeUsecase.OnChange(listener);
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

    public void RemoveListenerOnObjectDetectModeChanged(Action<ObjectDetectModeChangedEventArgs> listener)
    {
        _toggleObjectDetectModeUsecase.RemoveListener(listener);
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
}