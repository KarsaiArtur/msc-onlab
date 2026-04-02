using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class TutorialEditorManager : MonoBehaviour
{
    static private TutorialEditorManager instance;
    static public TutorialEditorManager Instance
    {
        get
        {
            return instance;
        }
    }
    public IHTutorial currentTutorial;
    public IHTutorial CurrentTutorial { get { return currentTutorial; } }
    public bool isInTutorialEditor = false;
    private ObservableList<IHTask> tutorialTasks;
    public ObservableList<IHTask> TutorialTasks
    {
        get
        {
            tutorialTasks ??= new ObservableList<IHTask>();
            return tutorialTasks;
        }
    }

    public void LoadTutorial(IHTutorial tutorial)
    {
        currentTutorial = tutorial;
        isInTutorialEditor = true;
        SceneManager.LoadScene("TutorialEditor");
        SpawnPointManager.Instance.SetPositions(Camera.main.transform.localPosition, currentTutorial.spawnPosition);

        tutorialTasks = new ObservableList<IHTask>();
        foreach (var task in currentTutorial.tasks ?? new List<IHTask>())
        {
            tutorialTasks.Add(task);
        }
    }

    public void ExitTutorial()
    {
        isInTutorialEditor = false;
        currentTutorial = null;
        SceneManager.LoadScene("TutorialMakerHub");
        SpawnPointManager.Instance.SetPositions(Camera.main.transform.localPosition, new Vector3Data(Vector3.zero));
    }

    public List<IHTask> GetAllTutorialTasks()
    {
        return TutorialTasks;
    }

    public IHTutorial SaveTutorial()
    {
        currentTutorial.tutorialObjects = new List<TutorialObjectData>();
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

        currentTutorial.tasks = tutorialTasks;
        return CurrentTutorial;
    }

    public void SetSpawnPoint()
    {
        var position = Camera.main.transform.localPosition + GameObject.FindGameObjectWithTag("XRRig").transform.position;
        currentTutorial.spawnPosition = new Vector3Data(position);
        ObjectManager.Instance.SetSpawnPointCube(position);
    }

    private void Start()
    {
        instance = this;
    }

    public void CreateTask(string id)
    {
        var newTask = new IHTask
        {
            id = id,
            title = "Task" + (TutorialTasks.Count + 1),
            description = "Task Description",
            imagePath = "",
        };
        TutorialTasks.Add(newTask);
    }

    public void AddTutorialTasksChangedAction(UnityAction action)
    {
        TutorialTasks.RemoveAllListeners();
        TutorialTasks.Changed += action;
    }

    public void ResetTutorialTasksChangedAction()
    {
        TutorialTasks.RemoveAllListeners();
    }

    public void MoveTaskUp(string taskID)
    {
        var originalIndex = TutorialTasks.FindIndex(t => t.id == taskID);

        var newIndex = Math.Max(0, originalIndex - 1);

        var task = TutorialTasks[originalIndex];
        TutorialTasks.RemoveAt(originalIndex);
        TutorialTasks.Insert(newIndex, task);
    }

    public void MoveTaskDown(string taskID)
    {
        var originalIndex = TutorialTasks.FindIndex(t => t.id == taskID);

        var newIndex = Math.Min(TutorialTasks.Count - 1, originalIndex + 1);
        
        var task = TutorialTasks[originalIndex];
        TutorialTasks.RemoveAt(originalIndex);
        TutorialTasks.Insert(newIndex, task);
    }

    public int GetTaskIndex(string taskID)
    {
        return TutorialTasks.FindIndex(t => t.id == taskID);
    }
}
