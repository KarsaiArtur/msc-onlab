using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class CustomObjectEditorManager : MonoBehaviour
{
    static private CustomObjectEditorManager instance;
    static public CustomObjectEditorManager Instance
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
    public IHCustomObject currentCustomObject;
    public IHCustomObject CurrentCustomObject { get { return currentCustomObject; } }
    public bool isInEditor = false;
    public GameObject spawnedCustomObject;
    public bool ProportionalScale { get; set; }

    public async Task LoadCustomObject(IHCustomObject customObject)
    {
        currentCustomObject = customObject;
        isInEditor = true;
        SceneManager.LoadScene("CustomObjectEditor");

        var loadedObject = await ObjectManager.Instance.LoadCustomObject(customObject);
        SetGizmo(loadedObject);
    }
    
    private void SetGizmo(GameObject loadedObject)
    {
        spawnedCustomObject = loadedObject;
        var gizmo = GameObject.FindGameObjectWithTag("SelectTransformGizmo").GetComponent<SelectTransformGizmo>();
        gizmo.EnableRuntimeTransformGameObj(spawnedCustomObject.transform);
        ProportionalScale = false;
        gizmo.SetProportionalScale(ProportionalScale);
    }

    public void ToggleProportionalScale()
    {
        var gizmo = GameObject.FindGameObjectWithTag("SelectTransformGizmo").GetComponent<SelectTransformGizmo>();
        ProportionalScale = !ProportionalScale;
        gizmo.SetProportionalScale(ProportionalScale);
    }

    public void ExitCustomObjectEditor()
    {
        isInEditor = false;
        currentCustomObject = null;
        SceneManager.LoadScene("TutorialMakerHub");
        //SpawnPointManager.Instance.SetPositions(Camera.main.transform.localPosition, new Vector3Data(Vector3.zero));
    }

    public async Task EditCustomObjectScale()
    {
        var scale = spawnedCustomObject.transform.localScale;
        var editScale = new Vector3Data{ x = scale.x, y = scale.y, z = scale.z };

        await customObjectPresenter.EditCustomObjectScale(currentCustomObject._id, editScale);

        /*currentTutorial.tutorialObjects = new List<TutorialObjectData>();
        foreach (var tutorialObject in ObjectManager.Instance.GetAllPlacedObjects())
        {
            currentTutorial.tutorialObjects.Add(tutorialObject.tutorialObject.ToData());
        }
        foreach (var task in tutorialTasks)
        {
            if (task.detectMode == DetectMode.DETECT_PLAYERS && task.objectDetectMode == ObjectDetectMode.PUT_IN_OBJECTS)
                task.targetNumber = 1;
            if (task.detectMode == DetectMode.DETECT_PLAYERS && task.objectDetectMode == ObjectDetectMode.TAKE_AWAY_OBJECTS)
                task.targetNumber = 0;
            task.targetAreas = new List<TargetAreaData>();
            var targetAreas = ObjectManager.Instance.GetTargetAreasByTaskID(task.id);
            foreach (var targetArea in targetAreas)
            {
                targetArea.tagName = task.tagName;
                task.targetAreas.Add(targetArea.ToData());
            }
        }

        currentTutorial.tasks = tutorialTasks;*/
    }

    private void Start()
    {
        instance = this;
    }
}
