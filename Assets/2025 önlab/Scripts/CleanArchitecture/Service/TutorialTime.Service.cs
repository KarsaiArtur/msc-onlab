using Mirror;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public class TutorialTimeService : ITutorialTimeService
{
    private readonly IHttpClientService _httpClientService;
    TutorialTimeDto tutorialTime;
    bool isCoop;

    public TutorialTimeService
    (
        IHttpClientService httpClientService
    )
    {
        _httpClientService = httpClientService;
    }

    public TutorialTimeDto StartTimer(TutorialTimeDto newTutorialTime, bool isCoop)
    {
        this.isCoop = isCoop;
        tutorialTime = newTutorialTime;
        newTutorialTime.startTime = NetworkTime.time;
        return newTutorialTime;
    }

    public void SetStartTime(TutorialTimeDto newTutorialTime)
    {
        tutorialTime = newTutorialTime;
    }

    public void SetTutorialTime(TutorialTimeDto newTutorialTime)
    {
        tutorialTime = newTutorialTime;
    }

    public TaskTimeSavedEventArgs SaveTaskTime(string taskId, CoopTaskPlayerType taskType)
    {
        if (taskId == null)
            return null;

        TaskTimeDto taskTime = null;
        var currentTime = NetworkTime.time;

        double sumTime = 0;

        if (!(tutorialTime.taskTimes == null || tutorialTime.taskTimes.Count == 0))
        {
            if (!isCoop)
            {
                sumTime = tutorialTime.taskTimes.Sum(t => t.timeInSeconds);
            }
            else
            {
                sumTime = tutorialTime.taskTimes.Where(t => t.taskPlayerType == taskType).Sum(t => t.timeInSeconds);
            }
        }

        taskTime = new TaskTimeDto
        {
            id = null,
            taskId = taskId,
            timeInSeconds = currentTime - tutorialTime.startTime - sumTime,
            taskPlayerType = taskType
        };

        tutorialTime.taskTimes.Add(taskTime);
        tutorialTime.timeInSeconds = currentTime - tutorialTime.startTime;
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

    public double GetLatestTaskStartTime(CoopTaskPlayerType taskType)
    {
        double sumTime = 0;

        if (!(tutorialTime.taskTimes == null || tutorialTime.taskTimes.Count == 0))
        {
            if (!isCoop)
            {
                sumTime = tutorialTime.taskTimes.Sum(t => t.timeInSeconds);
            }
            else
            {
                sumTime = tutorialTime.taskTimes.Where(t => t.taskPlayerType == taskType).Sum(t => t.timeInSeconds);
            }
        }

        return tutorialTime.startTime + sumTime;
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

    public async Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonById(string tutorialTimeId)
    {
        return await _httpClientService.GetTutorialTimeComparisonById(tutorialTimeId);
    }
}