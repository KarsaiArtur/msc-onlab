using System;
using System.Collections.Generic;

public class GetTutorialTaskUsecase
{
    private readonly ITutorialTaskService _service;
    public GetTutorialTaskUsecase(ITutorialTaskService service)
    {
        _service = service;
    }

    public List<TutorialTaskDto> GetAllTutorialTasks()
    {
        return _service.GetAllTutorialTasks();
    }

    public TutorialTaskDto GetTutorialTaskById(string id)
    {
        return _service.GetTutorialTaskById(id);
    }

    public GetTutorialTaskAndIndexDto GetTutorialTaskAndIndex(string id)
    {
        return _service.GetTutorialTaskAndIndex(id);
    }

    public TutorialTaskDto GetCurrentTask()
    {
        return _service.GetCurrentTask();
    }

    public void SetCurrentTask(string id)
    {
        _service.SetCurrentTask(id);
    }

    public void IncrementCurrentTask()
    {
        _service.IncrementCurrentTask();
    }

    public List<string> GetActiveTaskIds()
    {
        return _service.GetActiveTaskIds();
    }

    public List<TutorialTaskDto> GetActiveTasks()
    {
        return _service.GetActiveTasks();
    }
    
    public List<TutorialTaskDto> GetCompletedTasks()
    {
        return _service.GetCompletedTasks();
    }

    public string GetAdjacentTaskId(string id, int step)
    {
        return _service.GetAdjacentTaskId(id, step);
    }

    public List<TutorialTaskDto> GetEditedTutorialTasks()
    {
        return _service.GetEditedTutorialTasks();
    }
}