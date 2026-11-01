using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class GetTutorialTimeUsecase
{
    private readonly ITutorialTimeService _service;
    public GetTutorialTimeUsecase
    (
        ITutorialTimeService service
    )
    {
        _service = service;
    }

    public double GetStartTime()
    {
        return _service.GetStartTime();
    }

    public double GetFinishTime()
    {
        return _service.GetFinishTime();
    }

    public double GetLatestTaskStartTime(CoopTaskPlayerType taskType)
    {
        return _service.GetLatestTaskStartTime(taskType);
    }

    public double GetTaskTimeById(string taskId)
    {
        return _service.GetTaskTimeById(taskId);
    }

    public async Task<List<TutorialTimeLeaderboardItemDto>> GetTutorialTimeLeaderboard(string tutorialId)
    {
        return await _service.GetTutorialTimeLeaderboard(tutorialId);
    }

    public async Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonOwn(string tutorialId)
    {
        return await _service.GetTutorialTimeComparisonOwn(tutorialId);
    }

    public async Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonBest(string tutorialId)
    {
        return await _service.GetTutorialTimeComparisonBest(tutorialId);
    }

    public async Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonMedian(string tutorialId)
    {
        return await _service.GetTutorialTimeComparisonMedian(tutorialId);
    }

    public async Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonById(string tutorialTimeId)
    {
        return await _service.GetTutorialTimeComparisonById(tutorialTimeId);
    }
}