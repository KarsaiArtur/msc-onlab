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
    Task<List<IHTutorialTimeLeaderboardItem>> GetTutorialTimeLeaderboard(string tutorialId);
    Task<IHTutorialTimeCompareItem> GetTutorialTimegetComparisonOwn(string tutorialId);
    Task<IHTutorialTimeCompareItem> GetTutorialTimegetComparisonBest(string tutorialId);
    Task<IHTutorialTimeMedian> GetTutorialTimegetComparisonMedian(string tutorialId);
}