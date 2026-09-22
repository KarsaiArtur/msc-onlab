using System.Collections.Generic;
using System.Threading.Tasks;

public interface ITutorialListService
{
    List<TutorialDto> GetLocalTutorials();
    Task<List<TutorialDto>> GetUploadedTutorials();
    void SetSelectedTutorial(TutorialDto tutorial);
    TutorialDto GetSelectedTutorial();
}