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
    public ObservableList<IHTask> TutorialTasks {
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

        tutorialTasks = new ObservableList<IHTask>();
        foreach (var task in currentTutorial.tasks ?? new List<IHTask>())
        {
            tutorialTasks.Add(task);
        }

        //SceneManager.sceneLoaded += OnSceneLoaded;
    }

    //void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    //{
    //    tutorialTasks = new ObservableList<IHTask>();
    //    foreach (var task in currentTutorial.tasks)
    //    {
    //        tutorialTasks.Add(task);
    //    }
    //    if (currentTutorial.tutorialObjects != null)
    //    {
    //        foreach (var obj in currentTutorial.tutorialObjects)
    //        {
    //            ObjectManager.Instance.SpawnTutorialObjectFromData(obj);
    //        }
    //    }
    //    foreach (var task in tutorialTasks)
    //    {
    //        if (task.targetAreas != null)
    //        {
    //            foreach (var targetAreaData in task.targetAreas)
    //            {
    //                ObjectManager.Instance.SpawnTargetAreaFromData(targetAreaData);
    //            }
    //        }
    //    }
    //    SceneManager.sceneLoaded -= OnSceneLoaded;
    //}

    public void ExitTutorial()
    {
        isInTutorialEditor = false;
        currentTutorial = null;
        SceneManager.LoadScene("TutorialMakerHub");
    }

    public List<IHTask> GetAllTutorialTasks()
    {
        return TutorialTasks;
    }

    public IHTutorial SaveTutorial()
    {
        //var tutorialObjects = ObjectManager.Instance.GetAllPlacedObjects();
        //currentTutorial.tutorialObjects = tutorialObjects.ConvertAll((t) => new TutorialObjectData
        //(
        //    t.tutorialObject.id,
        //    t.tutorialObject.name,
        //    t.tutorialObject.transform.position,
        //    t.tutorialObject.transform.rotation.eulerAngles,
        //    t.tutorialObject.transform.localScale,
        //    t.tutorialObject.taskID,
        //    t.tutorialObject.tagName,
        //    t.tutorialObject.isLocked,
        //    t.tutorialObject.useGravity,
        //    t.tutorialObject.holdableByPlayer
        //));

        currentTutorial.tutorialObjects = new List<TutorialObjectData>();
        foreach (var tutorialObject in ObjectManager.Instance.GetAllPlacedObjects())
        {
            currentTutorial.tutorialObjects.Add(tutorialObject.tutorialObject.ToData());
        }
        foreach (var targetArea in ObjectManager.Instance.GetAllTargetAreas())
        {
            GetTaskByID(targetArea.taskID)?.targetAreas.Add(targetArea.ToData());
        }

        currentTutorial.tasks = tutorialTasks;
        return CurrentTutorial;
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
            completed = false,
            imagePath = "",
        };
        TutorialTasks.Add(newTask);
    }

    public void AddTutorialTasksChangedAction(UnityAction action)
    {
        TutorialTasks.RemoveAllListeners();
        TutorialTasks.Changed += action;
    }

    public IHTask GetTaskByID(string id)
    {
        return TutorialTasks.Find(t => t.id == id);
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
