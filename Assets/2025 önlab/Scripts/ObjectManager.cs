using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ObjectManager : MonoBehaviour
{
    TutorialObjectPresenter tutorialObjectPresenter;
    TargetAreaPresenter targetAreaPresenter;
    TutorialPresenter tutorialPresenter;
    TutorialTaskPresenter tutorialTaskPresenter;

    private void Awake()
    {
        instance = this;

        tutorialObjectPresenter = AppInit.Instance.TutorialObjectPresenter;
        targetAreaPresenter = AppInit.Instance.TargetAreaPresenter;
        tutorialPresenter = AppInit.Instance.TutorialPresenter;
        tutorialTaskPresenter = AppInit.Instance.TutorialTaskPresenter;

        IHTutorialObjects = tutorialObjectPrefabs.ConvertAll(t => new IHTutorialObject { tutorialObject = t });

        tutorialPresenter.AddListenerOnTutorialLoaded(OnTutorialLoaded);
        
        //tutorialObjectPresenter.AddListenerOnTargetAreaCreated(CreateNewTargetArea);

        /*IHTutorial currentTutorial = IHTutorial.FromData(tutorialPresenter.GetTutorial());
        var tutorialTasks = tutorialTaskPresenter.GetAllTutorialTasks();
        var iHTasks = tutorialTasks.ConvertAll(t => IHTask.FromData(t));

        if (TutorialEditorManager.Instance.isInTutorialEditor)
        {
            //SpawnObjects(TutorialEditorManager.Instance.currentTutorial, TutorialEditorManager.Instance.GetAllTutorialTasks());
            SpawnObjects(currentTutorial, iHTasks);
            var spawnPosition = currentTutorial.spawnPosition;
            SetSpawnPointCube(new Vector3(spawnPosition.x, spawnPointCube.transform.position.y, spawnPosition.z));
        }
        else if (TutorialPlayModeManager.Instance.isInPlayMode)
        {
            SpawnObjects(currentTutorial, iHTasks);
            //TutorialPlayModeManager.Instance.SubscribeToTargetAreaEvents();
        }*/
    }

    public void OnTutorialLoaded(TutorialLoadedEventArgs args)
    {
        //spawnPointCube = GameObject.FindWithTag("SpawnPointCube");
        var tutorialObjects = args.tutorialObjects;
        var targetAreas = args.targetAreas;
        //var tutorialTasks = args.tutorialTasks.ConvertAll(t => IHTask.FromData(t));
        var tutorial = IHTutorial.FromData(args.tutorial);

        if (TutorialEditorManager.Instance.IsInTutorialEditor)
        {
            SpawnObjects(tutorialObjects, targetAreas);

            var spawnPosition = tutorial.spawnPosition;
            //SetSpawnPointCube(new Vector3(spawnPosition.x, spawnPointCube.transform.position.y, spawnPosition.z));
        }
        else if (TutorialPlayModeManager.Instance.IsInTutorialPlayMode)
        {
            SpawnObjects(tutorialObjects, targetAreas);
        }
    }

    public void SpawnObjects(List<TutorialObjectDto> tutorialObjects, List<TargetAreaDto> targetAreas)
    {
        foreach (var obj in tutorialObjects)
        {
            CreateTutorialObjectFromData(obj);
        }
        foreach (var obj in targetAreas)
        {
            CreateTargetAreaFromData(obj);
        }
    }

    public void CreateNewObject(TutorialObject tutorialObject)
    {
        var tutorialId = tutorialPresenter.GetTutorial().id;
        Vector3 camPos = Camera.main.transform.position;
        var camDir = Camera.main.transform.forward;
        var pos = camPos + camDir;

        var objData = new TutorialObjectDto
        (
            MongoIdGenerator.Generate(),
            tutorialId,
            tutorialObject.name,
            new Vector3(pos.x, camPos.y - 0.5f, pos.z),
            Quaternion.identity.eulerAngles,
            Vector3.one,
            null,
            null,
            false,
            false,
            false,
            false,
            true,
            true
        );

        CreateTutorialObject(objData, tutorialObject);
    }

    public void CreateTutorialObjectFromData(TutorialObjectDto objData)
    {
        CreateTutorialObject(objData, tutorialObjectPrefabs[0]);
    }
    
    public void CreateTutorialObject(TutorialObjectDto objData, TutorialObject tutorialObjectPrefab)
    {
        var tutorialObject = Instantiate(
            tutorialObjectPrefab,
            objData.position.ToVector3(),
            Quaternion.Euler(objData.rotation.x, objData.rotation.y, objData.rotation.z)
        );
        tutorialObject.FromData(objData);
        
        tutorialObject.SetPresenter();
        tutorialObjectPresenter.AddObject(objData);
    }
    
    public void CreateTargetAreaFromData(TargetAreaDto objData)
    {
        var targetArea = Instantiate(
            targetAreaPrefab,
            new Vector3(objData.position.x, objData.position.y, objData.position.z),
            Quaternion.Euler(objData.rotation.x, objData.rotation.y, objData.rotation.z)
        );

        targetArea.FromData(objData);

        targetArea.SetPresenter();
        targetAreaPresenter.AddTargetArea(objData);

        targetArea.SetStartingObjectsInside();
    }

    public void ClearAllObjects()
    {
        tutorialObjectPresenter.ClearTutorialObjects();
        targetAreaPresenter.ClearTargetAreas();
    }

    //********************************************************************************
    [SerializeField] List<TutorialObject> tutorialObjectPrefabs;
    [SerializeField] public TargetArea targetAreaPrefab;
    List<IHTutorialObject> IHTutorialObjects;
    static private ObjectManager instance;
    [SerializeField] GameObject spawnPointCube;
    static public ObjectManager Instance
    {
        get
        {
            return instance;
        }
    }

    /*public List<TargetArea> GetAllTargetAreas()
    {
        return new List<TargetArea>();
    }*/

    public List<IHTutorialObject> GetAllTutorialObjects()
    {
        return IHTutorialObjects;
    }

    public void SetSpawnPointCube(Vector3 position)
    {
        spawnPointCube.transform.position = new Vector3(position.x, spawnPointCube.transform.position.y, position.z);
    }

    /*private void SpawnObjects(IHTutorial currentTutorial, List<IHTask> tasks)
    {
        if (currentTutorial.tutorialObjects != null)
        {
            foreach (var obj in currentTutorial.tutorialObjects)
            {
                CreateTutorialObjectFromData(obj);
            }
        }
        foreach (var task in tasks)
        {
            if (task.targetAreas != null)
            {
                foreach (var targetAreaData in task.targetAreas)
                {
                    CreateTargetAreaFromData(targetAreaData);
                }
            }
        }
    }*/
}
