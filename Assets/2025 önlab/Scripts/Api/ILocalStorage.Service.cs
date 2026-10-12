using System.Collections.Generic;

public interface ILocalStorageService
{
    string SaveZipLocally(byte[] zipBytes, string tutorialId, string userId);
    List<TutorialData> GetAllLocalSavedTutorials(string userId);
    LocalTutorialBundleDto LoadLocalTutorialZip(string tutorialId, string userId);
    void RemoveTutorialFromLocal(string tutorialId, string userId);
    bool IsTutorialInstalled(string tutorialId, string userId);
    TutorialData GetLocalTutorialData(string tutorialId, string userId);
    byte[] GetLocalTutorialPreviewImage(string tutorialId, string userId);
}