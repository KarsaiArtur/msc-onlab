using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public class TutorialListService : ITutorialListService
{
    private readonly ILocalStorageService _localStorageService;
    private readonly IHttpClientService _httpService;
    private readonly IPlayerService _playerService;

    public TutorialListService
    (
        ILocalStorageService localStorageService,
        IHttpClientService httpService,
        IPlayerService playerService
    )
    {
        _localStorageService = localStorageService;
        _httpService = httpService;
        _playerService = playerService;
    }

    public List<TutorialData> GetLocalTutorials(string userId = null)
    {
        var currentPlayer = _playerService.GetCurrentPlayer();
        var tutorials = _localStorageService.GetAllLocalSavedTutorials(currentPlayer.id);

        if (!string.IsNullOrEmpty(userId))
        {
            tutorials = tutorials.FindAll(tutorial => tutorial.createdBy == userId);
        }

        return tutorials;
    }

    public async Task<List<TutorialDto>> GetUploadedTutorials()
    {
        var tutorialListItems = await _httpService.GetUploadedTutorials();
        var currentPlayer = _playerService.GetCurrentPlayer();

        List<TutorialDto> tutorialDtos = new List<TutorialDto>();
        foreach (var tutorialListItem in tutorialListItems)
        {
            var localTutorial = _localStorageService.GetLocalTutorialData(tutorialListItem._id, currentPlayer.id);
            tutorialDtos.Add(TutorialDto.FromListItemDto(tutorialListItem, localTutorial, currentPlayer.ToData()));
        }
        return tutorialDtos;
    }

    public async Task<TutorialDto> GetUploadedTutorial(string tutorialId)
    {
        var currentPlayer = _playerService.GetCurrentPlayer();
        var tutorial = await _httpService.GetUploadedTutorial(tutorialId);
        var localTutorial = _localStorageService.GetLocalTutorialData(tutorial._id, currentPlayer.id);
        return TutorialDto.FromListItemDto(tutorial, localTutorial, currentPlayer.ToData());
    }

    public async Task<List<TutorialDto>> ListAddedTutorialsForUser()
    {
        var currentPlayer = _playerService.GetCurrentPlayer();
        var tutorialListItems = await _httpService.ListAddedTutorialsForUser();

        List<TutorialDto> tutorialDtos = new List<TutorialDto>();
        foreach (var tutorialListItem in tutorialListItems)
        {
            var localTutorial = _localStorageService.GetLocalTutorialData(tutorialListItem._id, currentPlayer.id);
            tutorialDtos.Add(TutorialDto.FromListItemDto(tutorialListItem, localTutorial, currentPlayer.ToData()));
        }
        return tutorialDtos;
    }

    public async Task<List<TutorialDto>> ListTutorialsForUser(string userId)
    {
        var uploadedTutorials = await _httpService.ListTutorialsForUser();
        var localTutorials = GetLocalTutorials(userId);
        var currentPlayer = _playerService.GetCurrentPlayer();

        var tutorialIds = uploadedTutorials.Select(t => t._id).Union(localTutorials.Select(t => t._id));

        var tutorialDtos = tutorialIds.Select(id =>
        {
            var serverData = uploadedTutorials.FirstOrDefault(t => t._id == id);
            var localData = localTutorials.FirstOrDefault(t => t._id == id);

            return TutorialDto.FromListItemDto(serverData, localData, currentPlayer.ToData());
        }).ToList();

        return tutorialDtos;
    }
}