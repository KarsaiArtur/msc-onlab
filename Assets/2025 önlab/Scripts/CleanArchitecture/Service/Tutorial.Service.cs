
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TutorialService : ITutorialService
{
    TutorialDto tutorial;
    private Repository<TutorialTaskDto> _tutorialTaskRepository;
    private Repository<TutorialTaskDto> _deletedTutorialTasksRepository;
    private Repository<TutorialObjectDto> _tutorialObjectsRepository;
    private Repository<TutorialObjectDto> _deletedTutorialObjectsRepository;
    private Repository<TargetAreaDto> _targetAreasRepository;
    private Repository<TargetAreaDto> _deletedTargetAreasRepository;

    public TutorialService
    (
        Repository<TutorialTaskDto> tutorialTaskRepository,
        Repository<TutorialTaskDto> deletedTutorialTasksRepository,
        Repository<TutorialObjectDto> tutorialObjectsRepository,
        Repository<TutorialObjectDto> deletedTutorialObjectsRepository,
        Repository<TargetAreaDto> targetAreasRepository,
        Repository<TargetAreaDto> deletedTargetAreasRepository
    )
    {
        _tutorialTaskRepository = tutorialTaskRepository;
        _deletedTutorialTasksRepository = deletedTutorialTasksRepository;
        _tutorialObjectsRepository = tutorialObjectsRepository;
        _deletedTutorialObjectsRepository = deletedTutorialObjectsRepository;
        _targetAreasRepository = targetAreasRepository;
        _deletedTargetAreasRepository = deletedTargetAreasRepository;
    }

    public void SetTutorial(TutorialDto tutorial)
    {
        Debug.Log("service " + tutorial.id);
        this.tutorial = tutorial;
    }

    public async void SaveTutorial(List<TutorialObjectDto> tutorialObjects, List<TutorialTaskDto> tutorialTasks, List<TargetAreaDto> targetAreas)
    {
        var tutorialObjectDatas = tutorialObjects.Select(obj => obj.ToData()).ToList();
        var targetAreaDatas = targetAreas.Select(obj => obj.ToData()).ToList();
        var tutorialTaskDatas = tutorialTasks.Select(obj => obj.ToData()).ToList();
        var tutorial = this.tutorial;

        var tutorialZip = ZipService.BuildZip(new ZipService.BuildZipRequest
        {
            tutorial = tutorial.ToData(),
            tutorialObjects = tutorialObjectDatas,
            targetAreas = targetAreaDatas,
            tutorialTasks = tutorialTaskDatas
        });

        HttpService.SaveZipLocally(tutorialZip, tutorial.id);
    }

    public LocalTutorialBundleDto LoadTutorial(string tutorialId)
    {
        var result = HttpService.LoadLocalTutorialZip(tutorialId);
        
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
        Debug.Log(tutorial);
        return tutorial;
    }
}