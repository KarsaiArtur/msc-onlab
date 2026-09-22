using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mirror;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class TutorialEditorManager : NetworkBehaviour
{
    static private TutorialEditorManager instance;
    static public TutorialEditorManager Instance
    {
        get
        {
            return instance;
        }
    }

    public TutorialPresenter Presenter
    {
        get
        {
            return AppInit.Instance.TutorialPresenter;
        }
    }
    public TutorialTaskPresenter TutorialTaskPresenter
    {
        get
        {
            return AppInit.Instance.TutorialTaskPresenter;
        }
    }
    public TutorialNetworkSync TutorialNetworkSync
    {
        get
        {
            return TutorialNetworkSync.Instance;
        }
    }

    public void StartTutorialEditor()
    {
        SceneManager.sceneLoaded += OnTutorialEditorLoaded;
        Debug.Log("OK");
        NetworkManager.singleton.ServerChangeScene("TutorialEditor");
    }
    
    public async void OnTutorialEditorLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "TutorialEditor")
        {
            await WaitForMirrorReady();
            SceneManager.sceneLoaded -= OnTutorialEditorLoaded;

            /*SpawnPointManager.Instance.SetPositions(
                Camera.main.transform.localPosition,
                loadedTutorial.spawnPosition
            );*/



            var selectedTutorial = Presenter.GetSelectedTutorial();
            TutorialNetworkSync.ChangeTutorialMode(TutorialMode.Editor);
            TutorialNetworkSync.LoadTutorial(selectedTutorial.id);
        }
    }

    private async Task WaitForMirrorReady()
    {
        while
        (
            !NetworkClient.ready ||
            NetworkClient.localPlayer == null ||
            TutorialNetworkSync.Instance == null
        )
        {
            await Task.Yield();
        }

        await Task.Yield();
    }

    public void ExitTutorial()
    {
        Presenter.SetTutorialMode(TutorialMode.Hub);
        SceneManager.LoadScene("TutorialMakerHub");
        SpawnPointManager.Instance.SetPositions(Camera.main.transform.localPosition, new Vector3Data(Vector3.zero));

        TutorialTaskPresenter.ClearTutorialTasks();
        ObjectManager.Instance.ClearAllObjects();
    }

    public bool IsInTutorialEditor
    {
        get
        {
            return Presenter.GetTutorialMode() == TutorialMode.Editor;
        }
    }

    /*public List<IHTask> GetAllTutorialTasks()
    {
        return TutorialTasks;
    }*/

    /*public IHTutorial SaveTutorial()
    {
        currentTutorial.tutorialObjects = new List<TutorialObjectDto>();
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
        return currentTutorial;
    }*/

    public void SetSpawnPoint()
    {
        var position = Camera.main.transform.localPosition + GameObject.FindGameObjectWithTag("XRRig").transform.position;
        Presenter.GetTutorial().spawnPosition = new Vector3Data(position);
        ObjectManager.Instance.SetSpawnPointCube(position);
    }

    private void Start()
    {
        instance = this;
    }

    /*public void AddTutorialTasksChangedAction(UnityAction action)
    {
        //TutorialTasks.RemoveAllListeners();
        //TutorialTasks.Changed += action;
    }*/

    /*public void MoveTaskUp(string taskID)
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
    }*/
}
