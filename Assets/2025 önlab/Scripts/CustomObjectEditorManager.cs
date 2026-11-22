
using Edgegap;
using Mirror;
using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CustomObjectEditorManager : MonoBehaviour
{
    private static CustomObjectEditorManager instance;

    public static CustomObjectEditorManager Instance
    {
        get
        {
            return instance;
        }
    }
    public CustomObjectPresenter customObjectPresenter
    {
        get
        {
            return AppInit.Instance.CustomObjectPresenter;
        }
    }
    public TutorialPresenter tutorialPresenter
    {
        get
        {
            return AppInit.Instance.TutorialPresenter;
        }
    }

    private IHCustomObject currentCustomObject;
    private GameObject spawnedCustomObject;
    private SelectTransformGizmo gizmo;
    private CustomObjectLoader customObjectLoader;

    private bool isLoading;
    private bool isSaving;

    public IHCustomObject CurrentCustomObject => currentCustomObject;
    public GameObject SpawnedCustomObject => spawnedCustomObject;
    public bool IsLoading => isLoading;
    public bool IsSaving => isSaving;

    public bool IsInEditor =>
        customObjectPresenter.GetScaleEditMode() != CustomObjectScaleEditMode.None;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetCustomObject(IHCustomObject customObject)
    {
        if (IsInEditor)
            return;

        currentCustomObject = customObject;
    }

    public void OpenEditor()
    {
        if (IsInEditor == false || isLoading || isSaving)
            return;

        if (currentCustomObject == null)
        {
            Debug.LogError("No custom object selected for editor.");
            customObjectPresenter.ExitScaleEdit();
            return;
        }

        if (NetworkClient.active || NetworkServer.active)
        {
            Debug.LogWarning("Custom Object editor cannot be opened during a network session.");
            customObjectPresenter.ExitScaleEdit();
            return;
        }

        isLoading = true;
        spawnedCustomObject = null;
        gizmo = null;

        SceneManager.sceneLoaded += OnEditorSceneLoaded;

        try
        {
            SceneManager.LoadScene("CustomObjectEditor");
        }
        catch (Exception ex)
        {
            SceneManager.sceneLoaded -= OnEditorSceneLoaded;
            isLoading = false;
            customObjectPresenter.ExitScaleEdit();
            Debug.LogError($"Failed to open Custom Object editor: {ex}");
        }
    }

    private void OnEditorSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "CustomObjectEditor")
            return;

        SceneManager.sceneLoaded -= OnEditorSceneLoaded;

        tutorialPresenter.ChangeSpawnPosition(Vector3.zero, true, false);

        StartCoroutine(InitializeEditor());
    }


    private void Update()
    {
        /*var objectManagerObject = GameObject.FindGameObjectWithTag("ObjectManager");
        var objectManagerComponent = objectManagerObject?.GetComponent<ObjectManager>();

        Debug.Log(
            $"Loading CustomObjectEditor | " +
            $"ObjectManager.Instance: {ObjectManager.Instance} | " +
            $"Scene: {SceneManager.GetActiveScene().name} | " +
            $"Found by tag: {objectManagerObject} | " +
            $"Component: {objectManagerComponent} | " +
            $"Tag: {(objectManagerObject != null ? objectManagerObject.tag : "NOT FOUND")}"
        );*/
    }

    private IEnumerator InitializeEditor()
    {
        yield return null;

        _ = LoadEditorObjectAsync();
    }

    private async Task LoadEditorObjectAsync()
    {
        try
        {
            if (ObjectManager.Instance == null)
                throw new Exception("ObjectManager not found in CustomObjectEditor scene.");

            customObjectLoader ??= new CustomObjectLoader(customObjectPresenter);

            var loadedObject = await customObjectLoader.CreateCustomObjectGameObject(
                currentCustomObject._id,
                currentCustomObject.scale,
                false
            );

            if (this == null || !IsInEditor)
                return;

            if (loadedObject == null)
                throw new Exception("Failed to load custom object.");

            spawnedCustomObject = loadedObject;

            var selectedScale = customObjectPresenter.GetScaleBeingEdited();

            if (selectedScale == null)
                throw new Exception("Selected custom object scale is missing.");

            spawnedCustomObject.transform.localScale =
                selectedScale.ToVector3();

            var gizmoObject = GameObject.FindGameObjectWithTag(
                "SelectTransformGizmo"
            );

            if (gizmoObject == null)
                throw new Exception("SelectTransformGizmo not found.");

            gizmo = gizmoObject.GetComponent<SelectTransformGizmo>();

            if (gizmo == null)
                throw new Exception("SelectTransformGizmo component not found.");

            gizmo.EnableRuntimeTransformGameObj(
                spawnedCustomObject.transform
            );

            gizmo.SelectWithLeftController(
                spawnedCustomObject.transform
            );

            ApplyProportionalScale();
        }
        catch (Exception ex)
        {
            Debug.LogError($"Failed to initialize Custom Object editor: {ex}");
        }
        finally
        {
            if (this != null)
                isLoading = false;
        }
    }

    public void ApplyProportionalScale()
    {
        if (gizmo == null)
            return;

        gizmo.SetProportionalScale(
            customObjectPresenter.GetProportionalScale()
        );
    }

    public Vector3Data GetCurrentScale()
    {
        if (spawnedCustomObject == null)
            return null;

        var scale = spawnedCustomObject.transform.localScale;

        return new Vector3Data
        {
            x = scale.x,
            y = scale.y,
            z = scale.z
        };
    }

    public async Task Save()
    {
        if (!IsInEditor)
            throw new InvalidOperationException("Scale editor is not active.");

        if (isLoading || isSaving)
            throw new InvalidOperationException("Scale editor is busy.");

        var scale = GetCurrentScale();

        if (scale == null)
            throw new InvalidOperationException("No custom object loaded.");

        isSaving = true;

        try
        {
            await customObjectPresenter.SaveEditedScale(scale);
        }
        finally
        {
            isSaving = false;
        }
    }

    public void ExitCustomObjectEditor()
    {
        if (!IsInEditor || isLoading || isSaving)
            return;

        SceneManager.sceneLoaded -= OnEditorSceneLoaded;

        customObjectPresenter.ExitScaleEdit();

        spawnedCustomObject = null;
        gizmo = null;

        SceneManager.LoadScene("TutorialMakerHub");

        tutorialPresenter.ChangeSpawnPosition(Vector3.zero, true, false);
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnEditorSceneLoaded;

        if (instance == this)
            instance = null;
    }
}
