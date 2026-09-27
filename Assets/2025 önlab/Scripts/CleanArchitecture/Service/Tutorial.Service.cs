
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
    TutorialDto tutorial;
    private Repository<TutorialTaskDto> _tutorialTaskRepository;
    private Repository<TutorialTaskDto> _deletedTutorialTasksRepository;
    private Repository<TutorialObjectDto> _tutorialObjectsRepository;
    private Repository<TutorialObjectDto> _deletedTutorialObjectsRepository;
    private Repository<TargetAreaDto> _targetAreasRepository;
    private Repository<TargetAreaDto> _deletedTargetAreasRepository;
    private TutorialMode _currentMode;
    private int _loadedClientCount = 0;
    

    public TutorialService
    (
        Repository<TutorialTaskDto> tutorialTaskRepository,
        Repository<TutorialTaskDto> deletedTutorialTasksRepository,
        Repository<TutorialObjectDto> tutorialObjectsRepository,
        Repository<TutorialObjectDto> deletedTutorialObjectsRepository,
        Repository<TargetAreaDto> targetAreasRepository,
        Repository<TargetAreaDto> deletedTargetAreasRepository,
        ILocalStorageService localStorageService,
        IHttpClientService httpClientService
    )
    {
        _tutorialTaskRepository = tutorialTaskRepository;
        _deletedTutorialTasksRepository = deletedTutorialTasksRepository;
        _tutorialObjectsRepository = tutorialObjectsRepository;
        _deletedTutorialObjectsRepository = deletedTutorialObjectsRepository;
        _targetAreasRepository = targetAreasRepository;
        _deletedTargetAreasRepository = deletedTargetAreasRepository;
        _localStorageService = localStorageService;
        _httpClientService = httpClientService;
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

    public async void SaveTutorial(List<TutorialObjectDto> tutorialObjects, List<TutorialTaskDto> tutorialTasks, List<TargetAreaDto> targetAreas)
    {
        var tutorialObjectDatas = tutorialObjects?.Select(obj => obj.ToData()).ToList();
        var targetAreaDatas = targetAreas?.Select(obj => obj.ToData()).ToList();
        var tutorialTaskDatas = tutorialTasks?.Select(obj => obj.ToData()).ToList();
        var tutorial = this.tutorial;
        tutorial.lastModifiedAt = System.DateTime.Now;

        var isInEditorMode = _currentMode == TutorialMode.Editor;
        if (!isInEditorMode)
        {
            var result = _localStorageService.LoadLocalTutorialZip(tutorial.id);
                Debug.Log("Load tutorial result " + result);
            
            if (result != null)
            {
                tutorialObjectDatas = result.tutorialObjects.ToList();
                targetAreaDatas = result.targetAreas.ToList();
                tutorialTaskDatas = result.tutorialTasks.ToList();
            }
        }
        this.tutorial.isPlayable = tutorialTaskDatas.Count > 0;

        var tutorialZip = BuildZip(new BuildZipRequest
        {
            tutorial = tutorial.ToData(),
            tutorialObjects = tutorialObjectDatas,
            targetAreas = targetAreaDatas,
            tutorialTasks = tutorialTaskDatas
        });

        _localStorageService.SaveZipLocally(tutorialZip, tutorial.id);
    }

    public LocalTutorialBundleDto LoadTutorial(string tutorialId)
    {
        var result = _localStorageService.LoadLocalTutorialZip(tutorialId);
        
        tutorial = TutorialDto.FromData(result.tutorial);

        return result;
    }

    /*public async void UploadTutorial()
    {
        var tutorialObjects = _tutorialObjectsRepository.GetItems().Select(obj => obj.ToData()).ToList();
        var targetAreas = _targetAreasRepository.GetItems().Select(obj => obj.ToData()).ToList();
        var tutorialTasks = _tutorialTaskRepository.GetItems().Select(obj => obj.ToData()).ToList();
        var deletedTutorialTasks = _deletedTutorialTasksRepository.GetItems().Select(obj => obj.id).ToList();
        var deletedTargetAreas = _deletedTargetAreasRepository.GetItems().Select(obj => obj.id).ToList();
        var deletedTutorialObjects = _deletedTutorialObjectsRepository.GetItems().Select(obj => obj.id).ToList();
        var tutorial = this.tutorial;

        var updatedTutorialObjectsDto = new UpdatedTutorialObjectsDto
        {
            updatedTutorialObjects = tutorialObjects,
            removedTutorialObjects = deletedTutorialObjects
        };
        var updatedTargetAreasDto = new UpdatedTargetAreasDto
        {
            updatedTargetAreas = targetAreas,
            removedTargetAreas = deletedTargetAreas
        };
        var updatedTutorialTasksDto = new UpdatedTutorialTasksDto
        {
            updatedTutorialTasks = tutorialTasks,
            removedTutorialTasks = deletedTutorialTasks
        };

        var tutorialZip = ZipService.BuildZip(new UpdateTutorialRequest
        {
            tutorial = tutorial.ToData(),
            tutorialObjects = updatedTutorialObjectsDto,
            targetAreas = updatedTargetAreasDto,
            tutorialTasks = updatedTutorialTasksDto
        });

        HttpService.SaveZipLocally(tutorialZip, tutorial.id);
    }*/

    public TutorialDto GetTutorial()
    {
        return tutorial;
    }

    public async Task<byte[]> DownloadTutorialZip(string tutorialId)
    {
        return await _httpClientService.DownloadTutorialZip(tutorialId);
    }

    public string SaveTutorialZipLocally(byte[] zipBytes, string tutorialId)
    {
        return _localStorageService.SaveZipLocally(zipBytes, tutorialId);
    }

    public void DeleteTutorialLocally(string tutorialId)
    {
        _localStorageService.RemoveTutorialFromLocal(tutorialId);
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
}