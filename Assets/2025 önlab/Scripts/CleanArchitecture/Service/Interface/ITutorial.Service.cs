using System.Collections.Generic;
using System.Threading.Tasks;

public interface ITutorialService
{
    void SaveTutorial(List<TutorialObjectDto> tutorialObjects, List<TutorialTaskDto> tutorialTasks, List<TargetAreaDto> targetAreas);
    LocalTutorialBundleDto LoadTutorial(string tutorialId);
    void SetTutorial(TutorialDto tutorial);
    void SetMode(TutorialMode mode);
    TutorialMode GetMode();
    TutorialDto GetTutorial();
    Task DownloadTutorialZip(string tutorialId);
    string SaveTutorialZipLocally(byte[] zipBytes, string tutorialId);
    void DeleteTutorialLocally(string tutorialId);

    void IncrementLoadedClientCount();
    int GetLoadedClientCount();
    void ClearLoadedClientCount();
    Task UploadTutorial();
}