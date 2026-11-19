using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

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
    void DeleteTutorialScreenshot();
    Task AddTutorialToLibrary(string tutorialId);
    Task UnaddTutorialFromLibrary(string tutorialId);
    Task<bool> ToggleTutorialPublished(string tutorialId);
    void SetPreviewImage(byte[] imageBytes);
    byte[] GetPendingPreviewImage();
    void ClearPendingPreviewImage();
    public Task<Sprite> LoadTutorialPreview(TutorialDto tutorialDto, string playerId, bool setPreviewImage = false);
    Vector3Data SetSpawnpoint(Vector3Data spawnpoint);
    bool ToggleIsCoop();
    bool SetIsCoop(bool isCoop);
    Task<bool> ToggleIsFinalized();
    bool SetIsFinalized(bool isFinalized);
    void SetPingType(PingType pingType);
    PingType GetPingType();
    bool TogglePingModeActive();
    bool IsPingModeActive();
    Task<string> PrepareTutorialGuide();
    void SetTutorialGuideAvailable(bool isAvailable);
    bool IsGuideAvailable();
    string SetTutorialTitle(string title);
    string SetTutorialDescription(string description);
}