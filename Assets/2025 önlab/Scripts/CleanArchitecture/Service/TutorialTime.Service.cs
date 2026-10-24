using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public class TutorialTimeService : ITutorialTimeService
{
    private readonly IHttpClientService _httpClientService;
    TutorialTimeDto tutorialTime;

    public TutorialTimeService
    (
        IHttpClientService httpClientService
    )
    {
        _httpClientService = httpClientService;
    }

    public TutorialTimeDto StartTimer(TutorialTimeDto newTutorialTime)
    {
        tutorialTime = newTutorialTime;
        newTutorialTime.startTime = Time.timeAsDouble;
        return newTutorialTime;
    }

    public void SetStartTime(TutorialTimeDto newTutorialTime)
    {
        tutorialTime = newTutorialTime;
    }

    public void SetTutorialTime(TutorialTimeDto tutorialTime)
    {
        this.tutorialTime = tutorialTime;
    }

    public TaskTimeSavedEventArgs SaveTaskTime(string taskId)
    {
        if (taskId == null)
            return null;

        TaskTimeDto taskTime = null;
        var currentTime = Time.timeAsDouble;

        if (tutorialTime.taskTimes == null || tutorialTime.taskTimes.Count == 0)
        {
            taskTime = new TaskTimeDto
            {
                id = null,
                taskId = taskId,
                timeInSeconds = currentTime - tutorialTime.startTime
            };
        }
        else
        {
            taskTime = new TaskTimeDto
            {
                id = null,
                taskId = taskId,
                timeInSeconds = currentTime - tutorialTime.startTime - tutorialTime.taskTimes.Sum(t => t.timeInSeconds)
            };
        }

        tutorialTime.taskTimes.Add(taskTime);
        tutorialTime.timeInSeconds = tutorialTime.taskTimes.Sum(t => t.timeInSeconds);
        return new TaskTimeSavedEventArgs(taskTime, tutorialTime.timeInSeconds);
    }

    public void AddTaskTime(TaskTimeDto taskTimeDto, double timeInSeconds)
    {
        tutorialTime.timeInSeconds = timeInSeconds;
        tutorialTime.taskTimes.Add(taskTimeDto);
    }

    public double GetStartTime()
    {
        return tutorialTime.startTime;
    }

    public double GetFinishTime()
    {
        return tutorialTime.timeInSeconds;
    }

    public double GetLatestTaskStartTime()
    {
        if (tutorialTime.taskTimes == null || tutorialTime.taskTimes.Count == 0)
        {
            return tutorialTime.startTime;
        }

        return tutorialTime.startTime + tutorialTime.taskTimes.Sum(t => t.timeInSeconds);
    }

    public double GetTaskTimeById(string taskId)
    {
        var taskTime = tutorialTime.taskTimes.FirstOrDefault(t => t.taskId == taskId);
        if (taskTime != null)
        {
            return taskTime.timeInSeconds;
        }
        return 0;
    }

    public async void UploadTime()
    {
        try
        {
            TutorialTimeData tutorialTimeData = await _httpClientService.UploadTutorialTime(tutorialTime.ToData());
            foreach (var taskTime in tutorialTime.taskTimes)
            {
                var taskTimeData = taskTime.ToData();
                taskTimeData.tutorialTimeId = tutorialTimeData._id;

                await UploadTaskTime(taskTimeData);
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Tutorial time upload failed: {ex}");
        }
    }

    public async Task UploadTaskTime(TaskTimeData taskTimeData)
    {
        await _httpClientService.UploadTaskTime(taskTimeData);
    }

    public async Task<List<TutorialTimeLeaderboardItemDto>> GetTutorialTimeLeaderboard(string tutorialId)
    {
        return await _httpClientService.GetTutorialTimeLeaderboard(tutorialId);
    }

    public async Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonOwn(string tutorialId)
    {
        return await _httpClientService.GetTutorialTimeComparisonOwn(tutorialId);
    }

    public async Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonBest(string tutorialId)
    {
        return await _httpClientService.GetTutorialTimeComparisonBest(tutorialId);
    }

    public async Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonMedian(string tutorialId)
    {
        return await _httpClientService.GetTutorialTimeComparisonMedian(tutorialId);
    }

    public async Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonById(string tutorialId, string tutorialTimeId)
    {
        return await _httpClientService.GetTutorialTimeComparisonById(tutorialId, tutorialTimeId);
    }
}