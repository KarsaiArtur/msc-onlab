using System.Collections.Generic;
using System.Threading.Tasks;

public class GetTutorialUsecase
{
    private readonly ITutorialService _tutorialService;
    private readonly ITutorialListService _tutorialListService;
    private readonly IPlayerService _playerService;

    public GetTutorialUsecase(ITutorialService tutorialService, ITutorialListService tutorialListService, IPlayerService playerService)
    {
        _tutorialService = tutorialService;
        _tutorialListService = tutorialListService;
        _playerService = playerService;
    }

    public TutorialDto GetTutorial()
    {
        return _tutorialService.GetTutorial();
    }

    public byte[] GetTutorialPreviewImage()
    {
        return _tutorialService.GetPendingPreviewImage();
    }

    public Task<List<TutorialDto>> GetUploadedTutorials()
    {
        var currentUserId = _playerService.GetCurrentPlayer().id;
        return _tutorialListService.GetUploadedTutorials();
    }

    public Task<List<TutorialDto>> ListAddedTutorialsForUser()
    {
        var currentUserId = _playerService.GetCurrentPlayer().id;
        return _tutorialListService.ListAddedTutorialsForUser();
    }

    public Task<List<TutorialDto>> ListTutorialsForUser()
    {
        var currentUserId = _playerService.GetCurrentPlayer().id;
        return _tutorialListService.ListTutorialsForUser(currentUserId);
    }
}