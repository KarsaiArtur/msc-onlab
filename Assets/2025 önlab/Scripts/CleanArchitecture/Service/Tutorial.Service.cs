
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using static ZipBuilderHelper;

public enum TutorialMode
{
    Hub,
    Editor,
    Play
}

public class TutorialService : ITutorialService
{
    private readonly ILocalStorageService _localStorageService;
    private readonly IHttpClientService _httpClientService;
    private readonly IPlayerService _playerService;
    TutorialDto tutorial;
    private TutorialMode _currentMode;
    private int _loadedClientCount = 0;
    

    public TutorialService
    (
        ILocalStorageService localStorageService,
        IHttpClientService httpClientService,
        IPlayerService playerService
    )
    {
        _localStorageService = localStorageService;
        _httpClientService = httpClientService;
        _playerService = playerService;
        _currentMode = TutorialMode.Hub;
    }

    public void SetTutorial(TutorialDto tutorial)
    {
        this.tutorial = tutorial;
    }

    public void SetMode(TutorialMode mode)
    {
        _currentMode = mode;
    }

    public TutorialMode GetMode()
    {
        return _currentMode;
    }

    public TutorialDto SaveTutorial(List<TutorialObjectDto> tutorialObjects, List<TutorialTaskDto> tutorialTasks, List<TargetAreaDto> targetAreas, DeletedListsData deletedListsData)
    {
        var tutorialObjectDatas = tutorialObjects?.Select(obj => obj.ToData()).ToList();
        var targetAreaDatas = targetAreas?.Select(obj => obj.ToData()).ToList();
        var tutorialTaskDatas = tutorialTasks?.Select(obj => obj.ToData()).ToList();
        var tutorial = this.tutorial;
        tutorial.localLastModifiedAt = System.DateTime.Now;
        var currentPlayer = _playerService.GetCurrentPlayer();

        var isInEditorMode = _currentMode == TutorialMode.Editor;
        if (!isInEditorMode)
        {
            var result = _localStorageService.LoadLocalTutorialZip(tutorial.id, currentPlayer.id);
            
            if (result != null)
            {
                tutorialObjectDatas = result.tutorialObjects.ToList();
                targetAreaDatas = result.targetAreas.ToList();
                tutorialTaskDatas = result.tutorialTasks.ToList();
                deletedListsData = result.deletedLists;
            }
        }
        this.tutorial.isPlayable = tutorialTaskDatas.Count > 0;

        var tutorialZip = BuildZip(new BuildZipRequest
        {
            tutorial = tutorial.ToData(),
            tutorialObjects = tutorialObjectDatas,
            targetAreas = targetAreaDatas,
            tutorialTasks = tutorialTaskDatas,
            deletedLists = deletedListsData
        });

        _localStorageService.SaveZipLocally(tutorialZip, tutorial.id, currentPlayer.id);

        SetTutorial(tutorial);
        
        return tutorial;
    }

    public LocalTutorialBundleDto LoadTutorial(string tutorialId)
    {
        var currentPlayer = _playerService.GetCurrentPlayer();
        return _localStorageService.LoadLocalTutorialZip(tutorialId, currentPlayer.id);
    }

    public async Task<TutorialDto> UploadTutorial()
    {
        if (tutorial == null)
        {
            Debug.LogError("UploadTutorial: tutorial is null");
            return null;
        }
        var currentPlayer = _playerService.GetCurrentPlayer();
        var localTutorial = _localStorageService.LoadLocalTutorialZip(tutorial.id, currentPlayer.id);

        if (localTutorial == null)
        {
            Debug.LogError($"UploadTutorial: local tutorial not found: {tutorial.id}");
            return null;
        }

        var updatedTutorialObjectsDto = new UpdatedTutorialObjectsDto
        {
            updatedTutorialObjects = localTutorial.tutorialObjects.Where(obj => obj.isEdited || obj.isNew).ToList(),
            removedTutorialObjects = localTutorial.deletedLists.deletedTutorialObjectIds
        };

        var updatedTargetAreasDto = new UpdatedTargetAreasDto
        {
            updatedTargetAreas = localTutorial.targetAreas.Where(area => area.isEdited || area.isNew).ToList(),
            removedTargetAreas = localTutorial.deletedLists.deletedTargetAreaIds
        };

        var updatedTutorialTasksDto = new UpdatedTutorialTasksDto
        {
            updatedTutorialTasks = localTutorial.tutorialTasks.Where(task => task.isEdited || task.isNew).ToList(),
            removedTutorialTasks = localTutorial.deletedLists.deletedTutorialTaskIds
        };

        var uploadedTutorialZip = BuildZip(new BuildZipRequest
        {
            tutorial = tutorial.ToData(),
            tutorialObjects = updatedTutorialObjectsDto,
            targetAreas = updatedTargetAreasDto,
            tutorialTasks = updatedTutorialTasksDto
        });

        var uploadedTutorial = await _httpClientService.UploadTutorialZip(uploadedTutorialZip);

        Debug.Log($"Tutorial uploaded successfully: {tutorial.id}");

        var tutorialObjectDatas = localTutorial.tutorialObjects;
        var targetAreaDatas = localTutorial.targetAreas;
        var tutorialTaskDatas = localTutorial.tutorialTasks;
        foreach (var obj in tutorialObjectDatas)
        {
            obj.isEdited = false;
            obj.isNew = false;
        }

        foreach (var targetArea in targetAreaDatas)
        {
            targetArea.isEdited = false;
            targetArea.isNew = false;
        }

        foreach (var task in tutorialTaskDatas)
        {
            task.isEdited = false;
            task.isNew = false;
        }

        tutorial.serverLastModifiedAt = uploadedTutorial.lastModifiedAt;
        tutorial.localLastModifiedAt = uploadedTutorial.lastModifiedAt;
        tutorial.isUploaded = true;

        var deletedListsData = new DeletedListsData
        {
            deletedTutorialObjectIds = new List<string>(),
            deletedTargetAreaIds = new List<string>(),
            deletedTutorialTaskIds = new List<string>()
        };

        var localTutorialZip = BuildZip(new BuildZipRequest
        {
            tutorial = tutorial.ToData(),
            tutorialObjects = tutorialObjectDatas,
            targetAreas = targetAreaDatas,
            tutorialTasks = tutorialTaskDatas,
            deletedLists = deletedListsData
        });

        _localStorageService.SaveZipLocally(localTutorialZip, tutorial.id, currentPlayer.id);

        return tutorial;
    }

    public TutorialDto GetTutorial()
    {
        return tutorial;
    }

    public async Task DownloadTutorialZip(string tutorialId)
    {
        var currentPlayer = _playerService.GetCurrentPlayer();
        var tutorialData = await _httpClientService.DownloadTutorialZip(tutorialId);
        _localStorageService.SaveZipLocally(tutorialData, tutorialId, currentPlayer.id);
        var downloadedTutorial = ParseZip(tutorialData).tutorial as TutorialData;
        tutorial = new TutorialDto
        {
            id = downloadedTutorial._id,
            title = downloadedTutorial.title,
            description = downloadedTutorial.description,
            isPlayable = downloadedTutorial.isPlayable,
            isAdded = tutorial.isAdded,
            isInstalled = true,
            isUploaded = tutorial.isUploaded,
            serverLastModifiedAt = downloadedTutorial.lastModifiedAt,
            localLastModifiedAt = downloadedTutorial.lastModifiedAt,
            spawnPosition = downloadedTutorial.spawnPosition,
            createdBy = tutorial.createdBy,
            isOwned = tutorial.isOwned,
            isPublic = downloadedTutorial.isPublic
        };
    }

    public async Task DeleteTutorialLocally(string tutorialId)
    {
        var currentPlayer = _playerService.GetCurrentPlayer();
        _localStorageService.RemoveTutorialFromLocal(tutorialId, currentPlayer.id);
        
        var uploadedTutorial = await _httpClientService.GetUploadedTutorial(tutorialId);
        tutorial = TutorialDto.FromListItemDto(uploadedTutorial, null);
    }

    public void IncrementLoadedClientCount()
    {
        _loadedClientCount++;
    }

    public int GetLoadedClientCount()
    {
        return _loadedClientCount;
    }

    public void ClearLoadedClientCount()
    {
        _loadedClientCount = 0;
    }

    public async Task AddTutorialToLibrary(string tutorialId)
    {
        await _httpClientService.AddTutorialToLibrary(tutorialId);
        tutorial.isAdded = true;
    }

    public async Task UnaddTutorialFromLibrary(string tutorialId)
    {
        await _httpClientService.UnaddTutorialFromLibrary(tutorialId);
        tutorial.isAdded = false;

        if (tutorial.isInstalled)
        {
            await DeleteTutorialLocally(tutorialId);
        }
    }

    public async Task<bool> ToggleTutorialPublished(string tutorialId)
    {
        return await _httpClientService.ToggleTutorialPublished(tutorialId);
    }
}