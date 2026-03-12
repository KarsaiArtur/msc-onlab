using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ObjectManager : MonoBehaviour
{
    ObservableList<TutorialObject> tutorialObjects;
    List<TargetArea> targetAreas;
    [SerializeField] List<TutorialObject> tutorialObjectPrefabs;
    [SerializeField] public TargetArea targetAreaPrefab;
    List<IHTutorialObject> IHTutorialObjects;
    static private ObjectManager instance;
    InteractiveObject activeObject;
    [SerializeField] GameObject spawnPointCube;
    static public ObjectManager Instance
    {
        get
        {
            return instance;
        }
    }
    public GravityPresenter gravityPresenter
    {
        get
        {
            return AppInit.Instance.GravityPresenter;
        }
    }
    public string ActiveObjectID
    {
        get
        {
            return activeObject != null ? activeObject.id : null;
        }
    }

    public TutorialObject FindObjectById(string id)
    {
        return tutorialObjects.Find(obj => obj.id == id && id != null && id != "");
    }

    public void SetActiveObject(InteractiveObject newActiveObject)
    {
        activeObject?.Deselect();
        activeObject = newActiveObject;

        if (activeObject is TutorialObject)
        {
            Debug.Log("Active object set to: " + (activeObject as TutorialObject).useGravity.Value);
            gravityPresenter.SetGravity((activeObject as TutorialObject).grabInteractable.useGravity);
        }
    }

    public void AddObject(TutorialObject tutorialObject)
    {
        tutorialObjects ??= new ObservableList<TutorialObject>();
        tutorialObjects.Add(tutorialObject);
    }

    public void DestroyObject(TutorialObject tutorialObject)
    {
        FindAndDeleteTargetAreasByTaskID(tutorialObject.taskID);
        tutorialObjects.Remove(tutorialObject);
        Destroy(tutorialObject.gameObject);
    }

    public void FindAndDeleteTargetAreasByTaskID(string taskID)
    {
        var targetAreasToDelete = targetAreas?.FindAll(t => t.taskID == taskID) ?? new ();
        foreach (var targetArea in targetAreasToDelete)
        {
            targetArea.DeleteObject();
        }
    }

    public void AddTargetArea(TargetArea targetArea)
    {
        targetAreas ??= new List<TargetArea>();
        targetAreas.Add(targetArea);
    }

    public void AddInteractiveObjectChangedAction(UnityAction action)
    {
        tutorialObjects.RemoveAllListeners();
        tutorialObjects.Changed += action;
    }

    public void DestroyTargetArea(TargetArea targetArea)
    {
        targetAreas.Remove(targetArea);
        Destroy(targetArea.gameObject);
    }

    public List<TargetArea> GetAllTargetAreas()
    {
        return targetAreas ??= new List<TargetArea>();
    }

    public List<TargetArea> GetTargetAreasByTaskID(string id)
    {
        targetAreas ??= new List<TargetArea>();
        return targetAreas.FindAll(t => t.taskID == id);
    }

    public List<IHTutorialObject> GetAllTutorialObjects()
    {
        return IHTutorialObjects;
    }

    public List<IHTutorialObject> GetAllPlacedObjects()
    {
        return tutorialObjects.ConvertAll(t => new IHTutorialObject { tutorialObject = t });
    }

    private void Start()
    {
        instance = this;
        tutorialObjects ??= new();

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
            TutorialPlayModeManager.Instance.InitTargetAreas();
        }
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
                SpawnTutorialObjectFromData(obj);
            }
        }
        foreach (var task in tasks)
        {
            if (task.targetAreas != null)
            {
                foreach (var targetAreaData in task.targetAreas)
                {
                    SpawnTargetAreaFromData(targetAreaData);
                }
            }
        }
    }

    public void SpawnTutorialObjectFromData(TutorialObjectData objData)
    {
        var tutorialObject = Instantiate(
            tutorialObjectPrefabs[0],
            new Vector3(objData.position.x, objData.position.y, objData.position.z),
            Quaternion.Euler(objData.rotation.x, objData.rotation.y, objData.rotation.z)
        );
        AddObject(tutorialObject);
        tutorialObject.FromData(objData);
    }

    public void SpawnTargetAreaFromData(TargetAreaData objData)
    {
        var targetArea = Instantiate(
            targetAreaPrefab,
            new Vector3(objData.position.x, objData.position.y, objData.position.z),
            Quaternion.Euler(objData.rotation.x, objData.rotation.y, objData.rotation.z)
        );
        targetArea.ShowCollider(false);
        AddTargetArea(targetArea);
        targetArea.FromData(objData);
    }
}
