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
    ActiveTaskChangedEventArgs ChangeActiveTask(string taskId);
    ActiveTaskChangedEventArgs SetActiveTask(List<string> taskIds, string prevTaskId);
    TaskCompletionChangedEventArgs CheckTaskCompletion(string taskId, int objectsInside);
    TaskCompletionChangedEventArgs SetTaskCompletion(string taskId, bool isReady, bool isChanged);
    void ClearTutorialTasks();
    DetectModeChangedEventArgs ToggleDetectMode(string taskId);
    DetectModeChangedEventArgs SetDetectMode(string taskId, DetectMode detectMode);
    CollisionDetectModeChangedEventArgs ToggleCollisionDetectMode(string taskId);
    CollisionDetectModeChangedEventArgs SetCollisionDetectMode(string taskId, CollisionDetectMode collisionDetectMode);
    TargetNumberChangedEventArgs ChangeTargetNumber(string taskId, bool increment);
    TargetNumberChangedEventArgs SetTargetNumber(string taskId, int targetNumber);
    TutorialTaskNameChangedEventArgs SetTutorialTaskName(string taskId, string name);
    TutorialTaskTagChangedEventArgs SetTutorialTaskTag(string taskId, string tagName);
    TutorialTaskDescriptionChangedEventArgs SetTutorialTaskDescription(string taskId, string description);
    NextTaskIdsChangedEventArgs AddNextTaskId(string taskId, string nextTaskId);
    NextTaskIdsChangedEventArgs RemoveNextTaskId(string taskId, string nextTaskId);
    NextTaskIdsChangedEventArgs SetNextTaskIds(string taskId, HashSet<string> nextTaskIds);
    TaskIsFirstChangedEventArgs SetTutorialTaskIsFirst(string taskId, bool isFirst, CoopTaskPlayerType taskPlayerType);
    GetTutorialTaskAndIndexDto GetTutorialTaskAndIndex(string id);
    TutorialTaskDto GetCurrentTask();
    void SetCurrentTask(string id);
    void IncrementCurrentTask();
    List<string> GetActiveTaskIds();
    List<TutorialTaskDto> GetActiveTasks();
    List<TutorialTaskDto> GetCompletedTasks();
    string GetAdjacentTaskId(string id, int step);
    List<TutorialTaskDto> GetEditedTutorialTasks();
    void SetTutorialTasks(List<TutorialTaskDto> tutorialTasks);
    List<TutorialTaskDto> GetDeletedTutorialTasks();
    void SetCoopSettings(bool isCoop, CoopTaskPlayerType taskPlayerType, PartyRole playerRole);
}