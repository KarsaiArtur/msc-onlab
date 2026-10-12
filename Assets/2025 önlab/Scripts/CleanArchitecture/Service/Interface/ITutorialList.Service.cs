using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public interface ITutorialListService
{
    List<TutorialData> GetLocalTutorials(string userId = null);
    Task<List<TutorialDto>> GetUploadedTutorials();
    Task<TutorialDto> GetUploadedTutorial(string tutorialId);
    Task<List<TutorialDto>> ListAddedTutorialsForUser();
    Task<List<TutorialDto>> ListTutorialsForUser(string userId);
}