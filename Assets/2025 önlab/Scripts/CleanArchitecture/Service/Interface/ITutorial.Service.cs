using System.Collections.Generic;
using System.Threading.Tasks;

public interface ITutorialService
{
    TutorialDto SaveTutorial(List<TutorialObjectDto> tutorialObjects, List<TutorialTaskDto> tutorialTasks, List<TargetAreaDto> targetAreas, DeletedListsData deletedListsData);
    LocalTutorialBundleDto LoadTutorial(string tutorialId);
    void SetTutorial(TutorialDto tutorial);
    void SetMode(TutorialMode mode);
    TutorialMode GetMode();
    TutorialDto GetTutorial();
    Task DownloadTutorialZip(string tutorialId);
    Task DeleteTutorialLocally(string tutorialId);

    void IncrementLoadedClientCount();
    int GetLoadedClientCount();
    void ClearLoadedClientCount();
    Task<TutorialDto> UploadTutorial();
    Task AddTutorialToLibrary(string tutorialId);
    Task UnaddTutorialFromLibrary(string tutorialId);
    Task<bool> ToggleTutorialPublished(string tutorialId);
}