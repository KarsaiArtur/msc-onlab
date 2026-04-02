using System;
using System.Collections.Generic;
using UnityEngine;

public class ObjectManager : MonoBehaviour
{
    TutorialObjectPresenter tutorialObjectPresenter;
    TargetAreaPresenter targetAreaPresenter;

    private void Start()
    {
        instance = this;

        tutorialObjectPresenter = AppInit.Instance.TutorialObjectPresenter;
        targetAreaPresenter = AppInit.Instance.TargetAreaPresenter;
        //tutorialObjectPresenter.AddListenerOnTargetAreaCreated(CreateNewTargetArea);

        IHTutorialObjects = tutorialObjectPrefabs.ConvertAll(t => new IHTutorialObject { tutorialObject = t });

        if (TutorialEditorManager.Instance.isInTutorialEditor)
        {
            SpawnObjects(TutorialEditorManager.Instance.currentTutorial, TutorialEditorManager.Instance.GetAllTutorialTasks());
            var spawnPosition = TutorialEditorManager.Instance.currentTutorial.spawnPosition;
            SetSpawnPointCube(new Vector3(spawnPosition.x, spawnPointCube.transform.position.y, spawnPosition.z));
        }
        else if (TutorialPlayModeManager.Instance.isInPlayMode)
        {
            SpawnObjects(TutorialPlayModeManager.Instance.currentTutorial, TutorialPlayModeManager.Instance.currentTutorial.tasks);
            //TutorialPlayModeManager.Instance.SubscribeToTargetAreaEvents();
        }
    }

    public void CreateNewObject(TutorialObject tutorialObject)
    {
        Vector3 camPos = Camera.main.transform.position;
        var camDir = Camera.main.transform.forward;
        var pos = camPos + camDir;

        var objData = new TutorialObjectDto
        (
            MongoIdGenerator.Generate(),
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

    private void SpawnObjects(IHTutorial currentTutorial, List<IHTask> tasks)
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
    }
}
