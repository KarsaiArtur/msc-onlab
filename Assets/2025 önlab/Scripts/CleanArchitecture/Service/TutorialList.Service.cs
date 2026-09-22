using System.Collections.Generic;
using System.Threading.Tasks;

public class TutorialListService : ITutorialListService
{
    private readonly ILocalStorageService _localStorageService;
    private readonly IHttpClientService _httpService;
    private Repository<TutorialDto> _tutorialLocalRepository;
    private Repository<TutorialDto> _tutorialUploadedRepository;
    private TutorialDto selectedTutorial;

    public TutorialListService
    (
        Repository<TutorialDto> tutorialLocalRepository,
        Repository<TutorialDto> tutorialUploadedRepository,
        ILocalStorageService localStorageService
    )
    {
        _tutorialLocalRepository = tutorialLocalRepository;
        _tutorialUploadedRepository = tutorialUploadedRepository;
        _localStorageService = localStorageService;
    }

    public List<TutorialDto> GetLocalTutorials()
    {
        var tutorials = _localStorageService.GetAllLocalSavedTutorials();
        _tutorialLocalRepository.ClearItems();
        var tutorialDtos = tutorials.ConvertAll(tutorial => TutorialDto.FromData(tutorial));
        _tutorialLocalRepository.AddItems(tutorialDtos);
        return _tutorialLocalRepository.GetItems();
    }

    public async Task<List<TutorialDto>> GetUploadedTutorials()
    {
        var tutorials = await _httpService.GetUploadedTutorials();
        _tutorialUploadedRepository.ClearItems();
        var tutorialDtos = tutorials.ConvertAll(tutorial => TutorialDto.FromData(tutorial));
        _tutorialUploadedRepository.AddItems(tutorialDtos);
        return _tutorialUploadedRepository.GetItems();
    }

    public void SetSelectedTutorial(TutorialDto tutorial)
    {
        selectedTutorial = tutorial;
    }

    public TutorialDto GetSelectedTutorial()
    {
        return selectedTutorial;
    }
}