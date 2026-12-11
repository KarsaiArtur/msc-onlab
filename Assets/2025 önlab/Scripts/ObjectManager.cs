using Mirror;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class ObjectManager : NetworkBehaviour
{
    [SerializeField] List<TutorialObjectPrefab> tutorialObjectPrefabs;
    [SerializeField] public TargetArea targetAreaPrefab;
    [SerializeField] TargetArea targetAreaFrame;
    [SerializeField] Material targetAreaMaterial;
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
    private CustomObjectLoader customObjectLoader;

    private void Start()
    {
        if (instance != null && instance != this)
        {
            instance.DisposeListeners();
        }
        instance = this;

        tutorialObjectPresenter = AppInit.Instance.TutorialObjectPresenter;
        targetAreaPresenter = AppInit.Instance.TargetAreaPresenter;
        tutorialPresenter = AppInit.Instance.TutorialPresenter;
        customObjectPresenter = AppInit.Instance.CustomObjectPresenter;
        customObjectLoader = new CustomObjectLoader(
            customObjectPresenter,
            targetAreaMaterial
        );

        tutorialPresenter.RemoveListenerOnTutorialLoaded(OnTutorialLoaded);
        tutorialPresenter.AddListenerOnTutorialLoaded(OnTutorialLoaded);
        tutorialPresenter.AddListenerOnSpawnPointChanged(OnSpawnPointChanged);
    }
    
    public void DisposeListeners()
    {
        tutorialPresenter.RemoveListenerOnTutorialLoaded(OnTutorialLoaded);
        tutorialPresenter.RemoveListenerOnSpawnPointChanged(OnSpawnPointChanged);
    }

    public void OnTutorialLoaded(TutorialLoadedEventArgs args)
    {
        var tutorialObjects = args.tutorialObjects;
        var targetAreas = args.targetAreas;
        var tutorialTasks = args.tutorialTasks;
        var tutorial = args.tutorial;

        if (tutorialPresenter.GetTutorialMode() == TutorialMode.Editor)
        {
            SpawnObjects(tutorialObjects, targetAreas, tutorialTasks);

            var spawnPosition = tutorial.spawnPosition;
            spawnPointCube = Instantiate(spawnPointCubePrefab, new Vector3(spawnPosition.x, -0.2f, spawnPosition.z), Quaternion.identity);
            NetworkServer.Spawn(spawnPointCube.gameObject);
        }
        else if (tutorialPresenter.GetTutorialMode() == TutorialMode.Play)
        {
            SpawnObjects(tutorialObjects, targetAreas, tutorialTasks);
        }
    }

    public void OnSpawnPointChanged(Vector3Data spawnPoint)
    {
        if (spawnPointCube == null)
        {
            spawnPointCube = GameObject.FindGameObjectWithTag("SpawnPointCube");
        }
        spawnPointCube.transform.position = new Vector3(spawnPoint.x, -0.2f, spawnPoint.z);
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
        if (objData.isCustomObjectPrefab)
        {
            tutorialObject = Instantiate(
                tutorialObjectPrefab,
                objData.position.ToVector3(),
                Quaternion.identity
            );

            tutorialObject.FromData(objData);

            NetworkServer.Spawn(tutorialObject.gameObject);

            RpcCreateCustomObject(
                tutorialObject.netId,
                objData.prefabId,
                childScale,
                false
            );
        }
        else
        {
            var prefab = tutorialObjectPrefabs.Find(p => p.tutorialObject.name == objData.prefabId);
            tutorialObject = Instantiate
            (
                prefab.tutorialObject,
                objData.position.ToVector3(),
                Quaternion.Euler(objData.rotation.x, objData.rotation.y, objData.rotation.z)
            );
            tutorialObject.FromData(objData);

            NetworkServer.Spawn(tutorialObject.gameObject);

            tutorialObject.RpcInitPrefab(objData);
        }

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
            objData.isConvex,
            objData.proportionalScale,
            objData.isCustomObjectPrefab,
            objData.prefabId
        );
    }

    [Server]
    public async Task CreateTargetAreaFromData(TargetAreaDto targetAreaDto, List<TutorialTaskDto> tutorialTasks)
    {
        TargetArea targetArea;
        if (targetAreaDto.isCustomObjectPrefab)
        {
            targetArea = Instantiate(
                targetAreaFrame,
                targetAreaDto.position.ToVector3(),
                Quaternion.identity
            );

            targetArea.FromData(targetAreaDto);
            NetworkServer.Spawn(targetArea.gameObject);

            RpcCreateCustomObject(
                targetArea.netId,
                targetAreaDto.prefabId,
                targetAreaDto.childScale,
                true
            );
        }
        else
        {
            targetArea = Instantiate(
                targetAreaPrefab,
                targetAreaDto.position.ToVector3(),
                Quaternion.Euler(targetAreaDto.rotation.x, targetAreaDto.rotation.y, targetAreaDto.rotation.z)
            );

            targetArea.FromData(targetAreaDto);

            NetworkServer.Spawn(targetArea.gameObject);

            targetArea.RpcInitPrefab(targetAreaDto);
        }

        if (tutorialTasks != null)
        {
            targetAreaDto.tagName = tutorialTasks.Find(t => t.id == targetAreaDto.taskId)?.tagName;
            targetAreaDto.detectMode = tutorialTasks.Find(t => t.id == targetAreaDto.taskId)?.detectMode ?? DetectMode.DETECT_OBJECTS;
            targetAreaDto.collisionDetectMode = tutorialTasks.Find(t => t.id == targetAreaDto.taskId)?.collisionDetectMode ?? CollisionDetectMode.COLLIDE;
        }

        RpcTargetAreaCreated(
            targetAreaDto.id,
            targetAreaDto.tutorialId,
            targetAreaDto.position.ToVector3(),
            targetAreaDto.rotation.ToVector3(),
            targetAreaDto.scale.ToVector3(),
            targetAreaDto.childScale.ToVector3(),
            targetAreaDto.taskId,
            targetAreaDto.tagName,
            targetAreaDto.detectMode,
            targetAreaDto.collisionDetectMode,
            targetAreaDto.isLocked,
            targetAreaDto.isSelected,
            targetAreaDto.isEdited,
            targetAreaDto.isNew,
            targetAreaDto.isVisible,
            targetAreaDto.proportionalScale,
            targetAreaDto.prefabId,
            targetAreaDto.isCustomObjectPrefab
        );
    }

    [ClientRpc]
    void RpcTutorialObjectCreated
    (
        string id,
        string tutorialId,
        string taskId,
        string objectName,
        string tagName,
        Vector3 position,
        Vector3 rotation,
        Vector3 scale,
        Vector3 childScale,
        bool isLocked,
        bool useGravity,
        CoopTaskPlayerType holdableByPlayer,
        bool phaseThrough,
        bool isConvex,
        bool proportionalScale,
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
            isConvex,
            proportionalScale,
            isCustomObjectPrefab,
            prefabId

        );

        tutorialObjectPresenter.AddObject(dto);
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
        bool isVisible,
        bool proportionalScale,
        string prefabId,
        bool isCustomObjectPrefab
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
            prefabId,
            isCustomObjectPrefab,
            isNew,
            detectMode,
            collisionDetectMode,
            isVisible,
            proportionalScale
        );

        targetAreaPresenter.AddTargetArea(dto);
    }

    public void ClearAllObjects()
    {
        tutorialObjectPresenter.ClearTutorialObjects();
    }

    public List<TutorialObjectPrefab> GetAllTutorialObjects()
    {
        return tutorialObjectPrefabs;
    }

    //******************************CUSTOM  OBJECT
    [SerializeField] TutorialObject tutorialObjectPrefab;

    [Command(requiresAuthority = false)]
    public async void CmdCreateCustomObject(string customObjectName, Vector3Data customObjectScale, string customObjectId, Vector3 position)
    {
       await CreateCustomObject(customObjectName, customObjectScale, customObjectId, position);
    }

    [Server]
    public async Task CreateCustomObject(string customObjectName, Vector3Data customObjectScale, string customObjectId, Vector3 pos)
    {
        var tutorialObject = Instantiate(
            tutorialObjectPrefab,
            new Vector3(pos.x, pos.y, pos.z),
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
            CoopTaskPlayerType.NONE,
            false,
            true,
            false,
            true,
            customObjectId,
            true,
            true
        );

        tutorialObject.FromData(objData);

        NetworkServer.Spawn(tutorialObject.gameObject);

        tutorialObjectPresenter.AddObject(objData);

        RpcCreateCustomObject(
            tutorialObject.netId,
            customObjectId,
            customObjectScale,
            false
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
            objData.isConvex,
            objData.proportionalScale,
            objData.isCustomObjectPrefab,
            objData.prefabId
        );
    }

    [ClientRpc]
    async void RpcCreateCustomObject(uint netId, string customObjectId, Vector3Data customObjectScale, bool isTargetArea)
    {
        if (!NetworkClient.spawned.TryGetValue(netId, out var identity))
            return;

        var interactiveObject = identity.GetComponent<InteractiveObject>();
        await AttachCustomObjectToInteractiveObject(
            interactiveObject,
            customObjectId,
            customObjectScale,
            isTargetArea
        );

        interactiveObject.InitCustom();
    }

    public async Task<GameObject> LoadCustomObject(IHCustomObject customObject)
    {
        return await customObjectLoader.CreateCustomObjectGameObject(
            customObject._id,
            customObject.scale,
            false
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

    private async Task AttachCustomObjectToInteractiveObject(
        InteractiveObject tutorialObject,
        string customObjectId,
        Vector3Data customObjectScale,
        bool isTargetArea
    )
    {
        GameObject obj = await customObjectLoader.CreateCustomObjectGameObject(
            customObjectId,
            customObjectScale,
            isTargetArea
        );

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
}
