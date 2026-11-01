using System.Collections.Generic;
using System.Threading.Tasks;

public interface ITutorialTimeService
{
    TutorialTimeDto StartTimer(TutorialTimeDto newTutorialTime, bool isCoop);
    void SetStartTime(TutorialTimeDto newTutorialTime);
    void SetTutorialTime(TutorialTimeDto newTutorialTime);
    TaskTimeSavedEventArgs SaveTaskTime(string taskId, CoopTaskPlayerType taskType);
    void AddTaskTime(TaskTimeDto taskTimeDto, double timeInSeconds);
    double GetStartTime();
    double GetFinishTime();
    double GetLatestTaskStartTime(CoopTaskPlayerType taskType);
    double GetTaskTimeById(string taskId);
    void UploadTime();
    Task<List<TutorialTimeLeaderboardItemDto>> GetTutorialTimeLeaderboard(string tutorialId);
    Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonOwn(string tutorialId);
    Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonBest(string tutorialId);
    Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonMedian(string tutorialId);
    Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonById(string tutorialTimeId);
}