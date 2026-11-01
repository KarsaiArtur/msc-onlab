using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class TutorialTimePresenter : MonoBehaviour
{
    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    private StartTutorialTimeUsecase _startTutorialTimeUsecase;
    private SaveTaskTimeUsecase _saveTaskTimeUsecase;
    private GetTutorialTimeUsecase _getTutorialTimeUsecase;

    public void SetUsecases
    (
        StartTutorialTimeUsecase startTutorialTimerUsecase,
        SaveTaskTimeUsecase saveTaskTimeUsecase,
        GetTutorialTimeUsecase getTutorialTimeUsecase
    )
    {
        _startTutorialTimeUsecase = startTutorialTimerUsecase;
        _saveTaskTimeUsecase = saveTaskTimeUsecase;
        _getTutorialTimeUsecase = getTutorialTimeUsecase;
    }

    public void StartTimer(TutorialTimeDto tutorialTime, bool isCoop)
    {
        _startTutorialTimeUsecase.StartTimer(tutorialTime, isCoop);
    }

    public void SetStartTime(TutorialTimeDto tutorialTime)
    {
        _startTutorialTimeUsecase.SetStartTime(tutorialTime);
    }

    public void SaveTaskTime(string taskId, CoopTaskPlayerType taskType)
    {
        _saveTaskTimeUsecase.SaveTaskTime(taskId, taskType);
    }

    public void AddTaskTime(TaskTimeDto taskTime, double timeInSeconds)
    {
        _saveTaskTimeUsecase.AddTaskTime(taskTime, timeInSeconds);
    }

    public double GetStartTime()
    {
        return _getTutorialTimeUsecase.GetStartTime();
    }

    public double GetFinishTime()
    {
        return _getTutorialTimeUsecase.GetFinishTime();
    }

    public double GetLatestTaskStartTime(CoopTaskPlayerType taskType)
    {
        return _getTutorialTimeUsecase.GetLatestTaskStartTime(taskType);
    }

    public double GetTaskTimeById(string taskId)
    {
        return _getTutorialTimeUsecase.GetTaskTimeById(taskId);
    }

    public void UploadTime()
    {
        _startTutorialTimeUsecase.UploadTime();
    }

    public async Task<List<TutorialTimeLeaderboardItemDto>> GetTutorialTimeLeaderboard(string tutorialId)
    {
        return await _getTutorialTimeUsecase.GetTutorialTimeLeaderboard(tutorialId);
    }

    public async Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonOwn(string tutorialId)
    {
        return await _getTutorialTimeUsecase.GetTutorialTimeComparisonOwn(tutorialId);
    }

    public async Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonBest(string tutorialId)
    {
        return await _getTutorialTimeUsecase.GetTutorialTimeComparisonBest(tutorialId);
    }

    public async Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonMedian(string tutorialId)
    {
        return await _getTutorialTimeUsecase.GetTutorialTimeComparisonMedian(tutorialId);
    }

    public async Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonById(string tutorialTimeId)
    {
        return await _getTutorialTimeUsecase.GetTutorialTimeComparisonById(tutorialTimeId);
    }

    //Add Listeners
    public void AddListenerOnTutorialTimerStarted(Action<TutorialTimeDto> listener)
    {
        _startTutorialTimeUsecase.OnChange(listener);
    }
    
    public void AddListenerOnTaskTimeSaved(Action<TaskTimeSavedEventArgs> listener)
    {
        _saveTaskTimeUsecase.OnChange(listener);
    }

    //Remove Listeners
    public void RemoveListenerOnTutorialTimerStarted(Action<TutorialTimeDto> listener)
    {
        _startTutorialTimeUsecase.RemoveListener(listener);
    }
    public void RemoveListenerOnTaskTimeSaved(Action<TaskTimeSavedEventArgs> listener)
    {
        _saveTaskTimeUsecase.RemoveListener(listener);
    }
}