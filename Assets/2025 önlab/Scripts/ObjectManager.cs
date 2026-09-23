using Mirror;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class ObjectManager : NetworkBehaviour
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
    CustomObjectPresenter customObjectPresenter;

    private void Start()
    {
        instance = this;

        tutorialObjectPresenter = AppInit.Instance.TutorialObjectPresenter;
        targetAreaPresenter = AppInit.Instance.TargetAreaPresenter;
        tutorialPresenter = AppInit.Instance.TutorialPresenter;
        customObjectPresenter = AppInit.Instance.CustomObjectPresenter;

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
        var tutorialObjects = args.tutorialObjects;
        var targetAreas = args.targetAreas;
        var tutorialTasks = args.tutorialTasks;
        var tutorial = IHTutorial.FromData(args.tutorial);

        if (TutorialEditorManager.Instance.IsInTutorialEditor)
        {
            SpawnObjects(tutorialObjects, targetAreas, tutorialTasks);

            var spawnPosition = tutorial.spawnPosition;
            spawnPointCube = Instantiate(spawnPointCubePrefab, new Vector3(spawnPosition.x, -0.2f, spawnPosition.z), Quaternion.identity);
        }
        else if (TutorialPlayModeManager.Instance.IsInTutorialPlayMode)
        {
            SpawnObjects(tutorialObjects, targetAreas, tutorialTasks);
        }
    }

    public void SetSpawnPointCube(Vector3 position)
    {
        spawnPointCube.transform.position = new Vector3(position.x, -0.25f, position.z);
    }

    bool isScaleEmpty(Vector3Data scale)
    {
        return scale.x == 0 && scale.y == 0 && scale.z == 0;
    }

    public void SpawnObjects(List<TutorialObjectDto> tutorialObjects, List<TargetAreaDto> targetAreas, List<TutorialTaskDto> tutorialTasks)
    {
        foreach (var obj in tutorialObjects)
        {
            CreateTutorialObjectFromData(obj, obj.childScale);
        }
        foreach (var obj in targetAreas)
        {
            CreateTargetAreaFromData(obj, tutorialTasks);
        }
    }

    public async Task CreateNewObject(TutorialObjectDto objData, Vector3Data childScale)
    {
        objData.tutorialId = tutorialPresenter.GetTutorial().id;

        await CreateTutorialObject(objData, childScale);
    }

    public async Task CreateTutorialObjectFromData(TutorialObjectDto objData, Vector3Data childScale)
    {
        await CreateTutorialObject(objData, childScale);
    }

    [Server]
    public async Task CreateTutorialObject(TutorialObjectDto objData, Vector3Data childScale) 
    {
        TutorialObject tutorialObject = null;
        //TODO CUSTOM OBJECT ÁG
        Debug.Log(objData.isCustomObjectPrefab);
        if (objData.isCustomObjectPrefab)
        {
            tutorialObject = Instantiate(
                tutorialObjectPrefab,
                objData.position.ToVector3(),
                Quaternion.Euler(objData.rotation.x, objData.rotation.y, objData.rotation.z)
            );

            tutorialObject.FromData(objData);

            NetworkServer.Spawn(tutorialObject.gameObject);

            RpcCreateCustomObject(
                tutorialObject.netId,
                objData.prefabId,
                childScale
            );
        }
        //PREFAB ÁG
        else
        {
            var prefab = tutorialObjectPrefabs.Find(p => p.name == objData.prefabId);
            tutorialObject = Instantiate
            (
                prefab,
                objData.position.ToVector3(),
                Quaternion.Euler(objData.rotation.x, objData.rotation.y, objData.rotation.z)
            );
            tutorialObject.FromData(objData);

            NetworkServer.Spawn(tutorialObject.gameObject);
        }

        if (objData.childScale.ToVector3() != Vector3.zero)
        {
            tutorialObjectPresenter.SetTutorialObjectTransform(objData.id, objData.position.ToVector3(), objData.rotation.ToVector3(), objData.scale.ToVector3(), objData.childScale.ToVector3());
        }
        tutorialObject.SetPresenter();

        RpcTutorialObjectCreated
        (
            objData.id,
            objData.tutorialId,
            objData.taskId,
            objData.name,
            objData.tagName,
            objData.position.ToVector3(),
            objData.rotation.ToVector3(),
            objData.scale.ToVector3(),
            objData.childScale.ToVector3(),
            objData.isLocked,
            objData.useGravity,
            objData.holdableByPlayer,
            objData.phaseThrough,
            objData.isCustomObjectPrefab,
            objData.prefabId
        );
    }

    [Server]
    public void CreateTargetAreaFromData(TargetAreaDto objData, List<TutorialTaskDto> tutorialTasks)
    {
        var targetArea = Instantiate
        (
            targetAreaPrefab,
            new Vector3(objData.position.x, objData.position.y, objData.position.z),
            Quaternion.Euler(objData.rotation.x, objData.rotation.y, objData.rotation.z)
        );
        targetArea.FromData(objData);
        NetworkServer.Spawn(targetArea.gameObject);

        if (tutorialTasks != null)
        {
            objData.tagName = tutorialTasks.Find(t => t.id == objData.taskId)?.tagName;
            objData.detectMode = tutorialTasks.Find(t => t.id == objData.taskId)?.detectMode ?? DetectMode.DETECT_OBJECTS;
            objData.collisionDetectMode = tutorialTasks.Find(t => t.id == objData.taskId)?.collisionDetectMode ?? CollisionDetectMode.COLLIDE;
        }

        //targetAreaPresenter.AddTargetArea(objData);
        if (objData.childScale.ToVector3() != Vector3.zero)
            targetAreaPresenter.SetTargetAreaTransform(objData.id, objData.position.ToVector3(), objData.rotation.ToVector3(), objData.scale.ToVector3(), objData.childScale.ToVector3());
        
        targetArea.SetPresenter();

        RpcTargetAreaCreated
        (
            objData.id,
            objData.tutorialId,
            objData.position.ToVector3(),
            objData.rotation.ToVector3(),
            objData.scale.ToVector3(),
            objData.childScale.ToVector3(),
            objData.taskId,
            objData.tagName,
            objData.detectMode,
            objData.collisionDetectMode,
            objData.isLocked,
            objData.isSelected,
            objData.isEdited,
            objData.isNew,
            objData.isVisible
        );
    }

    [ClientRpc]
    void RpcTutorialObjectCreated
    (
        string id,
        string tutorialId,
        string taskId,
        string tagName,
        string objectName,
        Vector3 position,
        Vector3 rotation,
        Vector3 scale,
        Vector3 childScale,
        bool isLocked,
        bool useGravity,
        bool holdableByPlayer,
        bool phaseThrough,
        bool isCustomObjectPrefab,
        string prefabId
    )
    {
        if (isServer)
            return;

        var dto = new TutorialObjectDto
        (
            id,
            tutorialId,
            objectName,
            position,
            rotation,
            scale,
            childScale,
            taskId,
            tagName,
            isLocked,
            useGravity,
            holdableByPlayer,
            phaseThrough,
            isCustomObjectPrefab,
            prefabId

        );

        tutorialObjectPresenter.AddObject(dto);
        if (childScale != Vector3.zero)
            tutorialObjectPresenter.SetTutorialObjectTransform(id, position, rotation, scale, childScale);
    }

    [ClientRpc]
    void RpcTargetAreaCreated
    (
        string id,
        string tutorialId,
        Vector3 position,
        Vector3 rotation,
        Vector3 scale,
        Vector3 childScale,
        string taskId,
        string tagName,
        DetectMode detectMode,
        CollisionDetectMode collisionDetectMode,
        bool isLocked,
        bool isSelected,
        bool isEdited,
        bool isNew,
        bool isVisible
    )
    {
        if (isServer)
            return;

        var dto = new TargetAreaDto
        (
            id,
            tutorialId,
            position,
            rotation,
            scale,
            childScale,
            taskId,
            tagName,
            isLocked,
            isSelected,
            isEdited,
            isNew,
            detectMode,
            collisionDetectMode,
            isVisible
        );

        targetAreaPresenter.AddTargetArea(dto);
        if (childScale != Vector3.zero)
            targetAreaPresenter.SetTargetAreaTransform(id, position, rotation, scale, childScale);
    }

    public void ClearAllObjects()
    {
        tutorialObjectPresenter.ClearTutorialObjects();
        //targetAreaPresenter.ClearTargetAreas();
    }

    public List<IHTutorialObject> GetAllTutorialObjects()
    {
        return IHTutorialObjects;
    }

    //******************************CUSTOM  OBJECT
    [SerializeField] TutorialObject tutorialObjectPrefab;

    [Command(requiresAuthority = false)]
    public async void CmdCreateCustomObject(string customObjectName, Vector3Data customObjectScale, string customObjectId)
    {
       await CreateCustomObject(customObjectName, customObjectScale, customObjectId);
    }

    [Server]
    public async Task CreateCustomObject(string customObjectName, Vector3Data customObjectScale, string customObjectId)
    {
        Vector3 camPos = Camera.main.transform.position;
        Vector3 camDir = Camera.main.transform.forward;
        Vector3 pos = camPos + camDir;

        var tutorialObject = Instantiate(
            tutorialObjectPrefab,
            new Vector3(pos.x, camPos.y - 0.5f, pos.z),
            Quaternion.identity
        );

        tutorialObject.id = Guid.NewGuid().ToString();
        tutorialObject.name = customObjectName;

        var objData = new TutorialObjectDto
        (
            MongoIdGenerator.Generate(),
            tutorialPresenter.GetTutorial().id,
            customObjectName,
            tutorialObject.transform.position,
            Quaternion.identity.eulerAngles,
            Vector3.one,
            customObjectScale.ToVector3(),
            null,
            null,
            false,
            false,
            false,
            false,
            true,
            customObjectId,
            true,
            true
        );

        tutorialObject.FromData(objData);

        NetworkServer.Spawn(tutorialObject.gameObject);

        tutorialObjectPresenter.AddObject(objData);

        tutorialObject.SetPresenter();

        RpcCreateCustomObject(
            tutorialObject.netId,
            customObjectId,
            customObjectScale
        );

        RpcTutorialObjectCreated
        (
            objData.id,
            objData.tutorialId,
            objData.taskId,
            objData.name,
            objData.tagName,
            objData.position.ToVector3(),
            objData.rotation.ToVector3(),
            objData.scale.ToVector3(),
            objData.childScale.ToVector3(),
            objData.isLocked,
            objData.useGravity,
            objData.holdableByPlayer,
            objData.phaseThrough,
            objData.isCustomObjectPrefab,
            objData.prefabId
        );
    }

    [ClientRpc]
    async void RpcCreateCustomObject(uint netId, string customObjectId, Vector3Data customObjectScale)
    {
        if (!NetworkClient.spawned.TryGetValue(netId, out var identity))
            return;

        await AttachCustomObjectToTutorialObject(
            identity.GetComponent<TutorialObject>(),
            customObjectId,
            customObjectScale
        );
    }

    public async Task<GameObject> LoadCustomObject(IHCustomObject customObject)
    {
        return await CreateCustomObjectGameObject(
            customObject.id,
            customObject.scale
        );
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

    private async Task AttachCustomObjectToTutorialObject(
        TutorialObject tutorialObject,
        string customObjectId,
        Vector3Data customObjectScale
    )
    {
        GameObject obj = await CreateCustomObjectGameObject(customObjectId, customObjectScale);

        obj.transform.SetParent(tutorialObject.transform);
        obj.transform.localPosition = Vector3.zero;

        tutorialObject.childGameObject = obj;

        if (tutorialObject.TryGetComponent<ObjectGrabInteractable>(out var interactable))
        {
            interactable.ReAddColliders();
            interactable.enabled = false;
            interactable.enabled = true;
        }
    }

    private async Task<GameObject> CreateCustomObjectGameObject(string customObjectId, Vector3Data customObjectScale)
    {
        byte[] glbData = await customObjectPresenter.LoadGlb(customObjectId);
        GameObject obj = await GlbLoaderHelper.LoadCustomObject(glbData);

        obj.tag = "InteractiveObject";

        foreach (var renderer in obj.GetComponentsInChildren<MeshRenderer>())
        {
            var collider = renderer.gameObject.AddComponent<MeshCollider>();
            collider.convex = true;
        }

        SetScale(obj, customObjectScale);

        return obj;
    }

    private void SetScale(GameObject spawnedCustomObject, Vector3Data newScale)
    {
        if (!isScaleEmpty(newScale))
        {
            spawnedCustomObject.transform.localScale = new Vector3(newScale.x, newScale.y, newScale.z);
        }
    }
}
