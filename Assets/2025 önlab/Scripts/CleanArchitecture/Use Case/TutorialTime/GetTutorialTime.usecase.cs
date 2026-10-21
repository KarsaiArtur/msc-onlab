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

    public void UploadTime()
    {
        _service.UploadTime();
    }

    public double GetStartTime()
    {
        return _service.GetStartTime();
    }

    public double GetFinishTime()
    {
        return _service.GetFinishTime();
    }

    public double GetLatestTaskStartTime()
    {
        return _service.GetLatestTaskStartTime();
    }

    public double GetTaskTimeById(string taskId)
    {
        return _service.GetTaskTimeById(taskId);
    }

    public async Task<List<IHTutorialTimeLeaderboardItem>> GetTutorialTimeLeaderboard(string tutorialId)
    {
        return await _service.GetTutorialTimeLeaderboard(tutorialId);
    }
}