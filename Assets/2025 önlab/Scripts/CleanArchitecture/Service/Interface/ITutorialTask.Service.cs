using System.Collections.Generic;

public interface ITutorialTaskService
{
    TutorialTaskAddedEventArgs AddTutorialTask(TutorialTaskDto tutorialTaskData);
    List<TutorialTaskAddedEventArgs> AddTutorialTasks(List<TutorialTaskDto> tutorialTaskData);
    TutorialTaskRemovedEventArgs RemoveTutorialTask(string taskId);
    TutorialTaskRemovedEventArgs RemoveTutorialTaskByObjectId(string objectId);
    TutorialTaskMovedEventArgs MoveTutorialTask(string id, bool isUp);
    List<TutorialTaskDto> GetAllTutorialTasks();
    TutorialTaskDto GetTutorialTaskById(string id);
    ActiveTaskChangedEventArgs ChangeActiveTask();
    ActiveTaskChangedEventArgs SetActiveTask(string taskId);
    void SetStartingObjectsInside(int objectsInside, string taskId);
    TaskCompletionChangedEventArgs CheckTaskCompletion(int objectsInside);
    TaskCompletionChangedEventArgs SetTaskCompletion(bool isCompleted, bool isChanged);
    void ClearTutorialTasks();
    DetectModeChangedEventArgs ToggleDetectMode(string taskId);
    ObjectDetectModeChangedEventArgs ToggleObjectDetectMode(string taskId);
    CollisionDetectModeChangedEventArgs ToggleCollisionDetectMode(string taskId);
    TargetNumberChangedEventArgs ChangeTargetNumber(string taskId, bool increment);
    TutorialTaskNameChangedEventArgs SetTutorialTaskName(string taskId, string name);
    TutorialTaskTagChangedEventArgs SetTutorialTaskTag(string taskId, string tagName);
    TutorialTaskDescriptionChangedEventArgs SetTutorialTaskDescription(string taskId, string description);
    GetTutorialTaskAndIndexDto GetTutorialTaskAndIndex(string id);
    string GetActiveTaskId();
    string GetAdjacentTaskId(string id, int step);
    List<TutorialTaskDto> GetEditedTutorialTasks();
    void SetTutorialTasks(List<TutorialTaskDto> tutorialTasks);
}