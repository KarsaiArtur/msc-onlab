using System.Collections.Generic;
using System.Threading.Tasks;

public interface ITutorialTimeService
{
    TutorialTimeDto StartTimer(TutorialTimeDto tutorialTime);
    void SetStartTime(TutorialTimeDto tutorialTime);
    void SetTutorialTime(TutorialTimeDto tutorialTime);
    TaskTimeSavedEventArgs SaveTaskTime(string taskId);
    void AddTaskTime(TaskTimeDto taskTimeDto, double timeInSeconds);
    double GetStartTime();
    double GetFinishTime();
    double GetLatestTaskStartTime();
    double GetTaskTimeById(string taskId);
    void UploadTime();
    Task<List<TutorialTimeLeaderboardItemDto>> GetTutorialTimeLeaderboard(string tutorialId);
    Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonOwn(string tutorialId);
    Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonBest(string tutorialId);
    Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonMedian(string tutorialId);
    Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonById(string tutorialId, string tutorialTimeId);
}