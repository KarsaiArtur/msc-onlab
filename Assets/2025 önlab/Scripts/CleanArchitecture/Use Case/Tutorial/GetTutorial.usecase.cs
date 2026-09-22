using System.Collections.Generic;
using System.Threading.Tasks;

public class GetTutorialUsecase
{
    private readonly ITutorialService _tutorialService;
    private readonly ITutorialListService _tutorialListService;

    public GetTutorialUsecase(ITutorialService tutorialService, ITutorialListService tutorialListService)
    {
        _tutorialService = tutorialService;
        _tutorialListService = tutorialListService;
    }

    public TutorialDto GetTutorial()
    {
        return _tutorialService.GetTutorial();
    }

    public List<TutorialDto> GetLocalTutorials()
    {
        return _tutorialListService.GetLocalTutorials();
    }

    public Task<List<TutorialDto>> GetUploadedTutorials()
    {
        return _tutorialListService.GetUploadedTutorials();
    }
    
    public void SetSelectedTutorial(TutorialDto tutorialId)
    {
        _tutorialListService.SetSelectedTutorial(tutorialId);
    }

    public TutorialDto GetSelectedTutorial()
    {
        return _tutorialListService.GetSelectedTutorial();
    }
}