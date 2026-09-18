using System.Collections.Generic;

public interface ILocalStorageService
{
    string SaveZipLocally(byte[] zipBytes, string tutorialId);
    List<TutorialData> GetAllLocalSavedTutorials();
    LocalTutorialBundleDto LoadLocalTutorialZip(string tutorialId);
    IHTutorial LoadTutorialFromJsonById(string id);
    void SaveTutorialJson(IHTutorial tutorial);
    void RemoveTutorialFromLocal(string tutorialId);
    IHTutorial SaveTutorialLocal(IHTutorial tutorial);
}