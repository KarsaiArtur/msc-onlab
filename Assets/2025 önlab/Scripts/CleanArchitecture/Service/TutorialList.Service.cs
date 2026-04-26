using System.Collections.Generic;
using System.Threading.Tasks;

public class TutorialListService : ITutorialListService
{
    private Repository<TutorialDto> _tutorialLocalRepository;
    private Repository<TutorialDto> _tutorialUploadedRepository;
    public HttpService HttpService
    {
        get
        {
            return HttpService.Instance;
        }
    }

    public TutorialListService
    (
        Repository<TutorialDto> tutorialLocalRepository,
        Repository<TutorialDto> tutorialUploadedRepository
    )
    {
        _tutorialLocalRepository = tutorialLocalRepository;
        _tutorialUploadedRepository = tutorialUploadedRepository;
    }

    public List<TutorialDto> GetLocalTutorials()
    {
        var tutorials = HttpService.GetAllLocalSavedTutorials();
        _tutorialLocalRepository.ClearItems();
        var tutorialDtos = tutorials.ConvertAll(tutorial => TutorialDto.FromData(tutorial));
        _tutorialLocalRepository.AddItems(tutorialDtos);
        return _tutorialLocalRepository.GetItems();
    }

    public async Task<List<TutorialDto>> GetUploadedTutorials()
    {
        var tutorials = await HttpService.GetUploadedTutorials();
        _tutorialUploadedRepository.ClearItems();
        var tutorialDtos = tutorials.ConvertAll(tutorial => TutorialDto.FromData(tutorial));
        _tutorialUploadedRepository.AddItems(tutorialDtos);
        return _tutorialUploadedRepository.GetItems();
    }
}