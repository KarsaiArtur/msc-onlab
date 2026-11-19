using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UglyToad.PdfPig;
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
    private byte[] pendingPreviewImage;
    private PingType _pingType = PingType.Marker;
    private bool _isPingModeActive = false;
    public bool isGuideAvailable = false;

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

    public void SetPreviewImage(byte[] imageBytes)
    {
        pendingPreviewImage = imageBytes;
    }

    public byte[] GetPendingPreviewImage()
    {
        return pendingPreviewImage;
    }

    public void ClearPendingPreviewImage()
    {
        pendingPreviewImage = null;
    }

    public TutorialDto SaveTutorial(List<TutorialObjectDto> tutorialObjects, List<TutorialTaskDto> tutorialTasks, List<TargetAreaDto> targetAreas, DeletedListsData deletedListsData)
    {
        var tutorialObjectDatas = tutorialObjects?.Select(obj => obj.ToData()).ToList();
        var targetAreaDatas = targetAreas?.Select(obj => obj.ToData()).ToList();
        var tutorialTaskDatas = tutorialTasks?.Select(obj => obj.ToData()).ToList();
        var tutorial = this.tutorial;
        tutorial.localLastModifiedAt = System.DateTime.UtcNow;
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
            previewImage = pendingPreviewImage,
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
            tutorialTasks = updatedTutorialTasksDto,
            previewImage = pendingPreviewImage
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
            previewImage = pendingPreviewImage,
            deletedLists = deletedListsData
        });

        _localStorageService.SaveZipLocally(localTutorialZip, tutorial.id, currentPlayer.id);

        return tutorial;
    }

    public void DeleteTutorialScreenshot()
    {
        if (tutorial == null)
            return;

        pendingPreviewImage = null;

        var playerId = _playerService.GetCurrentPlayer().id;
        var localTutorial = _localStorageService.LoadLocalTutorialZip(
            tutorial.id, playerId
        );

        if (localTutorial == null)
            return;

        var zip = BuildZip(new BuildZipRequest
        {
            tutorial = tutorial.ToData(),
            tutorialObjects = localTutorial.tutorialObjects,
            tutorialTasks = localTutorial.tutorialTasks,
            targetAreas = localTutorial.targetAreas,
            deletedLists = localTutorial.deletedLists,
            previewImage = null
        });

        _localStorageService.SaveZipLocally(zip, tutorial.id, playerId);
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
        var parsedZip = ParseZip(tutorialData);
        var downloadedTutorial = parsedZip.tutorial as TutorialData;
        pendingPreviewImage = parsedZip.previewImage;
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
            isPublic = downloadedTutorial.isPublic,
            isCoop = downloadedTutorial.isCoop,
            hasEditAccess = tutorial.hasEditAccess,
        };
    }

    public async Task DeleteTutorialLocally(string tutorialId)
    {
        var currentPlayer = _playerService.GetCurrentPlayer();
        _localStorageService.RemoveTutorialFromLocal(tutorialId, currentPlayer.id);
        
        var uploadedTutorial = await _httpClientService.GetUploadedTutorial(tutorialId);
        pendingPreviewImage = await _httpClientService.LoadTutorialPreviewBytes(tutorialId);
        tutorial = TutorialDto.FromListItemDto(uploadedTutorial, null, currentPlayer.ToData());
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
        tutorial.hasEditAccess = false;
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

    public async Task<Sprite> LoadTutorialPreview(TutorialDto tutorialDto, string playerId, bool setPreviewImage = false)
    {
        if (tutorialDto == null)
            return null;

        if (tutorialDto.isInstalled)
        {
            var previewImage = _localStorageService.GetLocalTutorialPreviewImage(tutorialDto.id, playerId);

            if (previewImage == null || previewImage.Length == 0)
                return null;

            var texture = new Texture2D(2, 2);

            if (!texture.LoadImage(previewImage, true))
            {
                Object.Destroy(texture);
                return null;
            }

            if (setPreviewImage)
            {
                SetPreviewImage(previewImage);
            }

            return Sprite.Create(
                texture,
                new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f)
            );
        }

        if (tutorialDto.isUploaded)
        {
            var previewImage = await _httpClientService.LoadTutorialPreview(tutorialDto.id);

            if (setPreviewImage)
            {
                SetPreviewImage(previewImage.texture.EncodeToPNG());
            }

            return previewImage;
        }

        return null;
    }

    public Vector3Data SetSpawnpoint(Vector3Data spawnpoint)
    {
        if (tutorial != null)
        {
            tutorial.spawnPosition = spawnpoint;
            return tutorial.spawnPosition;
        }
        return null;
    }

    public bool ToggleIsCoop()
    {
        if (tutorial != null)
        {
            tutorial.isCoop = !tutorial.isCoop;
            return tutorial.isCoop;
        }
        return false;
    }

    public bool SetIsCoop(bool isCoop)
    {
        if (tutorial != null)
        {
            tutorial.isCoop = isCoop;
            return tutorial.isCoop;
        }
        return false;
    }

    public async Task<bool> ToggleIsFinalized()
    {
        if (tutorial != null)
        {
            tutorial.isFinalized = !tutorial.isFinalized;

            try
            {
                await _httpClientService.SetTutorialFinalized(tutorial.id, tutorial.isFinalized);
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"Tutorial set finalized failed: {ex}");
                return false;
            }

            var currentPlayer = _playerService.GetCurrentPlayer();

            var result = _localStorageService.LoadLocalTutorialZip(tutorial.id, currentPlayer.id);

            List<TutorialObjectData> tutorialObjectDatas = new List<TutorialObjectData>();
            List<TargetAreaData> targetAreaDatas = new List<TargetAreaData>();
            List<TutorialTaskData> tutorialTaskDatas = new List<TutorialTaskData>();
            DeletedListsData deletedListsData = new();

            if (result != null)
            {
                tutorialObjectDatas = result.tutorialObjects.ToList();
                targetAreaDatas = result.targetAreas.ToList();
                tutorialTaskDatas = result.tutorialTasks.ToList();
                deletedListsData = result.deletedLists;
            }

            var tutorialZip = BuildZip(new BuildZipRequest
            {
                tutorial = tutorial.ToData(),
                tutorialObjects = tutorialObjectDatas,
                targetAreas = targetAreaDatas,
                tutorialTasks = tutorialTaskDatas,
                previewImage = pendingPreviewImage,
                deletedLists = deletedListsData
            });

            _localStorageService.SaveZipLocally(tutorialZip, tutorial.id, currentPlayer.id);

            return tutorial.isFinalized;
        }
        return false;
    }

    public bool SetIsFinalized(bool isFinalized)
    {
        if (tutorial != null)
        {
            tutorial.isFinalized = isFinalized;
            return tutorial.isFinalized;
        }
        return false;
    }

    public void SetPingType(PingType pingType)
    {
        _pingType = pingType;
    }

    public PingType GetPingType()
    {
        return _pingType;
    }

    public bool TogglePingModeActive()
    {
        _isPingModeActive = !_isPingModeActive;
        return _isPingModeActive;
    }

    public bool IsPingModeActive()
    {
        return _isPingModeActive;
    }
    
    public async Task<string> PrepareTutorialGuide()
    {
        isGuideAvailable = false;

        var guide = await _httpClientService.GetTutorialGuide(tutorial.id);

        if (guide == null)
        {
            return null;
        }

        string text = "";

        using (var document = PdfDocument.Open(guide))
        {
            foreach (var page in document.GetPages())
            {
                text += page.Text;
            }
        }

        return text;
    }

    public void SetTutorialGuideAvailable(bool isGuideAvailable)
    {
        this.isGuideAvailable = isGuideAvailable;
    }

    public bool IsGuideAvailable()
    {
        return isGuideAvailable;
    }

    public string SetTutorialTitle(string title)
    {
        if (tutorial != null)
        {
            tutorial.title = title;
            return tutorial.title;
        }
        return null;
    }

    public string SetTutorialDescription(string description)
    {
        if (tutorial != null)
        {
            tutorial.description = description;
            return tutorial.description;
        }
        return null;
    }
}