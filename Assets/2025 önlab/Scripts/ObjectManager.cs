using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class ObjectManager : MonoBehaviour
{
    [SerializeField] List<TutorialObject> tutorialObjectPrefabs;
    [SerializeField] public TargetArea targetAreaPrefab;
    List<IHTutorialObject> IHTutorialObjects;
    static private ObjectManager instance;
    [SerializeField] GameObject spawnPointCubePrefab;
    GameObject spawnPointCube;
    static public ObjectManager Instance
    {
        get
        {
            return instance;
        }
    }

    TutorialObjectPresenter tutorialObjectPresenter;
    TargetAreaPresenter targetAreaPresenter;
    TutorialPresenter tutorialPresenter;
    TutorialTaskPresenter tutorialTaskPresenter;

    private void Start()
    {
        instance = this;

        tutorialObjectPresenter = AppInit.Instance.TutorialObjectPresenter;
        targetAreaPresenter = AppInit.Instance.TargetAreaPresenter;
        tutorialPresenter = AppInit.Instance.TutorialPresenter;
        tutorialTaskPresenter = AppInit.Instance.TutorialTaskPresenter;

        Debug.Log("tutorialObjectPrefabs: " + tutorialObjectPrefabs?.Count);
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
            spawnPointCube = Instantiate(spawnPointCubePrefab, new Vector3(spawnPosition.x, -0.25f, spawnPosition.z), Quaternion.identity);
        }
        else if (TutorialPlayModeManager.Instance.IsInTutorialPlayMode)
        {
            SpawnObjects(tutorialObjects, targetAreas);
        }
    }
    public void SetSpawnPointCube(Vector3 position)
    {
        spawnPointCube.transform.position = new Vector3(position.x, -0.25f, position.z);
    }

    bool isScaleEmpty(Scale scale)
    {
        return scale.x == 0 && scale.y == 0 && scale.z == 0;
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

    public List<IHTutorialObject> GetAllTutorialObjects()
    {
        return IHTutorialObjects;
    }

    //******************************CUSTOM  OBJECT


    ObservableList<TutorialObject> tutorialObjects;
    [SerializeField] TutorialObject tutorialObjectPrefab;

    public async Task CreateCustomObject(IHCustomObject customObject)
    {
        Vector3 camPos = Camera.main.transform.position;
        var camDir = Camera.main.transform.forward;
        var pos = camPos + camDir;
        var customobject = await LoadCustomObject(customObject);
        var objectTop = GetObjectTop(customobject);

        customObject.id = Guid.NewGuid().ToString();

        var tutorialObject = Instantiate(tutorialObjectPrefab, new Vector3(pos.x, camPos.y - 0.5f, pos.z), Quaternion.identity);
        tutorialObject.id = Guid.NewGuid().ToString();
        tutorialObject.name = customObject.name;
        customobject.transform.SetParent(tutorialObject.transform);
        customobject.transform.localPosition = Vector3.zero;

        var objectGrabInteractable = tutorialObject.GetComponent<ObjectGrabInteractable>();
        if (objectGrabInteractable != null)
        {
            objectGrabInteractable.ReAddColliders();
            objectGrabInteractable.enabled = false;
            objectGrabInteractable.enabled = true;
        }

        AddObject(tutorialObject);

        tutorialObject.uiYPosition = objectTop + 0.25f;
    }

    public void AddObject(TutorialObject tutorialObject)
    {
        tutorialObjects ??= new ObservableList<TutorialObject>();
        tutorialObjects.Add(tutorialObject);
    }

    public async Task<GameObject> LoadCustomObject(IHCustomObject customObject)
    {
        var glbData = await HttpService.Instance.LoadGlb(customObject.id);
        var spawnedCustomObject = await HttpService.Instance.LoadCustomObject(glbData);

        var meshRenderers = spawnedCustomObject.transform.GetComponentsInChildren<MeshRenderer>();
        spawnedCustomObject.gameObject.tag = "InteractiveObject";
        foreach (var renderer in meshRenderers)
        {
            var collider = renderer.gameObject.AddComponent<MeshCollider>();
            collider.convex = true;
        }

        SetScale(spawnedCustomObject, customObject);
        return spawnedCustomObject;
    }

    float GetObjectTop(GameObject obj)
    {
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();

        Bounds bounds = renderers[0].bounds;

        foreach (Renderer r in renderers)
        {
            bounds.Encapsulate(r.bounds);
        }

        return bounds.max.y;
    }

    private void SetScale(GameObject spawnedCustomObject, IHCustomObject currentCustomObject)
    {
        if (!isScaleEmpty(currentCustomObject.scale))
        {
            spawnedCustomObject.transform.localScale = new Vector3(currentCustomObject.scale.x, currentCustomObject.scale.y, currentCustomObject.scale.z);
        }
    }

    public void ResetInteractiveObjectChangedAction()
    {
        tutorialObjects.RemoveAllListeners();
    }

    //********************************************************************************

    /*public List<TargetArea> GetAllTargetAreas()
    {
        return tutorialObjects.Find(obj => obj.id == id && id != null && id != "");
    }

    public void SetActiveObject(InteractiveObject newActiveObject)
    {
        activeObject?.Deselect();
        activeObject = newActiveObject;
    }

    public async Task CreateCustomObject(IHCustomObject customObject)
    {
        Vector3 camPos = Camera.main.transform.position;
        var camDir = Camera.main.transform.forward;
        var pos = camPos + camDir;
        var customobject = await LoadCustomObject(customObject);
        var objectTop = GetObjectTop(customobject);

        customObject.id = Guid.NewGuid().ToString();

        var tutorialObject = Instantiate(tutorialObjectPrefab, new Vector3(pos.x, camPos.y - 0.5f, pos.z), Quaternion.identity);
        tutorialObject.id = Guid.NewGuid().ToString();
        tutorialObject.name = customObject.name;
        customobject.transform.SetParent(tutorialObject.transform);
        customobject.transform.localPosition = Vector3.zero;

        var objectGrabInteractable = tutorialObject.GetComponent<ObjectGrabInteractable>();
        if (objectGrabInteractable != null)
        {
            objectGrabInteractable.ReAddColliders();
            objectGrabInteractable.enabled = false;
            objectGrabInteractable.enabled = true;
        }

        AddObject(tutorialObject);

        tutorialObject.uiYPosition = objectTop + 0.25f;
    }

    public async Task<GameObject> LoadCustomObject(IHCustomObject customObject)
    {
        var glbData = await HttpService.Instance.LoadGlb(customObject.id);
        var spawnedCustomObject = await HttpService.Instance.LoadCustomObject(glbData);

        var meshRenderers = spawnedCustomObject.transform.GetComponentsInChildren<MeshRenderer>();
        spawnedCustomObject.gameObject.tag = "InteractiveObject";
        foreach (var renderer in meshRenderers)
        {
            var collider = renderer.gameObject.AddComponent<MeshCollider>();
            collider.convex = true;
        }

        SetScale(spawnedCustomObject, customObject);
        return spawnedCustomObject;
    }

    float GetObjectTop(GameObject obj)
    {
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();

        Bounds bounds = renderers[0].bounds;

        foreach (Renderer r in renderers)
        {
            bounds.Encapsulate(r.bounds);
        }

        return bounds.max.y;
    }

    private void SetScale(GameObject spawnedCustomObject, IHCustomObject currentCustomObject)
    {
        if (!isScaleEmpty(currentCustomObject.scale))
        {
            spawnedCustomObject.transform.localScale = new Vector3(currentCustomObject.scale.x, currentCustomObject.scale.y, currentCustomObject.scale.z);
        }
    }

    bool isScaleEmpty(Scale scale)
    {
        return scale.x == 0 && scale.y == 0 && scale.z == 0;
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

    public void ResetInteractiveObjectChangedAction()
    {
        tutorialObjects.RemoveAllListeners();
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
        return new List<TargetArea>();
    }*/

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
