using System.Collections.Generic;

public interface ITutorialService
{
    void SaveTutorial(List<TutorialObjectDto> tutorialObjects, List<TutorialTaskDto> tutorialTasks, List<TargetAreaDto> targetAreas);
    LocalTutorialBundleDto LoadTutorial(string tutorialId);
    void SetTutorial(TutorialDto tutorial);
    TutorialDto GetTutorial();
}