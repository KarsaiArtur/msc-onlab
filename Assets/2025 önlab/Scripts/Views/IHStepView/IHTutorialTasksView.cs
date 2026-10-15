using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.Rendering.Universal.Internal;
using UnityEngine.UI;

public class IHTutorialTasksView : IHStepView
{
    string currentTaskId;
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

    [SerializeField] Image targetImage;
    [SerializeField] Color disabledButtonColor;
    [SerializeField] Color disabledTextColor;
    [SerializeField] Color enabledButtonColor;
    [SerializeField] Image tutorialCompletedIcon;

    void Awake()
    {
        doneButton.onClick.AddListener(() => TaskDone());
        backwardButton.onClick.AddListener(() => Step(-1));
        forwardButton.onClick.AddListener(() => Step(1));

        //extraButton.onClick.AddListener(() => LoadImage());
        //extraButton.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "Help";
    }

    public override void BuildView(List<IHViewElement> elements)
    {
        var lastTaskIndex = elements.Count - 1;
        
        if (elements.Count > 0 && elements.All(e => e is IHTask))
        {
            this.elements = elements;

            BuildStep();
        }
        else
        {
            Debug.LogError("IHTutorialTasksView csak IHTask elemekkel használható!");
        }
    }
    
    public override void InitListeners(InfoHub infoHub)
    {
        base.InitListeners(infoHub);

        TutorialTaskPresenter.AddListenerOnTaskCompletionChanged(OnTaskCompletionChanged);
        TutorialTaskPresenter.AddListenerOnActiveTaskChanged(OnActiveTaskChanged);

        /*TutorialPlayModeManager.Instance.AddCurrentTaskCompletedChangedAction((bool isCompleted) =>
        {
            infoHub?.ReBuildView();
        });
        
        TutorialPlayModeManager.Instance.AddTutorialCompletedChangedAction((bool isCompleted) =>
        {
            infoHub?.ReBuildView();
        });*/
    }

    public override void DisposeListeners()
    {
        base.DisposeListeners();

        TutorialTaskPresenter.RemoveListenerOnTaskCompletionChanged(OnTaskCompletionChanged);
        TutorialTaskPresenter.RemoveListenerOnActiveTaskChanged(OnActiveTaskChanged);
    }

    public void OnTaskCompletionChanged(TaskCompletionChangedEventArgs args)
    {
        if (args.isChanged)
        {
            BuildStep();
        }
    }

    public void OnActiveTaskChanged(ActiveTaskChangedEventArgs args)
    {
        if (args.taskIds != null && args.taskIds.Any())
        {
            currentTaskId = TutorialTaskPresenter.GetCurrentTask()?.id;
        }
        else
        {
            tutorialCompletedIcon.gameObject.SetActive(true);
        }

        BuildStep();
    }

    void Step(int stepCount)
    {
        currentTaskId = TutorialTaskPresenter.GetAdjacentTaskId(currentTaskId, stepCount);
        TutorialTaskPresenter.SetCurrentTask(currentTaskId);

        //currentTaskIndex += stepCount;
        BuildStep();
    }

    void TaskDone()
    {
        TutorialNetworkSync.CmdChangeActiveTask(currentTaskId);
    }

    private void DisableButton(Button button, bool enabled)
    {
        button.enabled = enabled;
        button.GetComponent<Image>().color = enabled ? enabledButtonColor : disabledButtonColor;
        button.transform.GetChild(0).GetComponent<TextMeshProUGUI>().color = enabled ? Color.white : disabledTextColor;
    }
    
    void BuildStep()
    {
        currentTaskId = TutorialTaskPresenter.GetCurrentTask()?.id;
        var currentTask = TutorialTaskPresenter.GetTutorialTaskAndIndex(currentTaskId);

        titleText.text = currentTask.title;
        descriptionText.text = currentTask.description;
        currentStepText.text = (currentTask.index + 1).ToString();
        allStepText.text = currentTask.count.ToString();

        backwardButton.gameObject.SetActive(currentTask.count > 1);
        forwardButton.gameObject.SetActive(currentTask.count > 1);
        doneButton.gameObject.SetActive(currentTask.isActive);
        completedIcon.gameObject.SetActive(currentTask.isCompleted && !currentTask.isActive);
        tutorialCompletedIcon.gameObject.SetActive(currentTask.isTutorialCompleted);
        DisableButton(doneButton, (currentTask.isReady && !currentTask.isCompleted));



        /*currentElement = elements[currentTaskIndex] as IHTask;
        titleText.text = currentElement.title;
        descriptionText.text = currentElement.description;
        currentStepText.text = (currentTaskIndex + 1).ToString();

        backwardButton.gameObject.SetActive(currentTaskIndex > 0);
        forwardButton.gameObject.SetActive(!isLastElement());

        var isTaskCompleted = TutorialPlayModeManager.Instance.IsCompleted(currentElement);

        var currentTask = TutorialPlayModeManager.Instance.CurrentTask;
        
        var isCurrentElementTheCurrentTask = currentTask != null ? currentTask.id.Equals(currentElement.id) : false;

        doneButton.gameObject.SetActive(!isTaskCompleted && isCurrentElementTheCurrentTask);
        completedIcon.gameObject.SetActive(isTaskCompleted);


        
        var isCurrentTaskCompleted = TutorialPlayModeManager.Instance.isCurrentTaskCompleted.Value;
        DisableButton(doneButton, isCurrentTaskCompleted);
        //extraButton.interactable = currentElement.imagePath != null;*/

        //tutorialCompletedIcon.gameObject.SetActive(TutorialPlayModeManager.Instance.isTutorialCompleted.Value);
    }

    /*bool isLastElement()
    {
        return currentTaskIndex == lastTaskIndex;
    }*/

    /*void LoadImage()
    {
        StartCoroutine(DownloadImage(currentElement.imagePath));
    }

    private IEnumerator DownloadImage(string url)
    {
        UnityWebRequest request = UnityWebRequestTexture.GetTexture(url);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Error: " + request.error);
        }
        else
        {
            Texture2D texture = DownloadHandlerTexture.GetContent(request);
            Sprite sprite = Sprite.Create(
                texture,
                new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f)
            );

            targetImage.sprite = sprite;
        }
    }*/
    
    /*public override Task<List<IHViewElement>> GetElements()
    {
        return Task.FromResult(TutorialPlayModeManager.Instance.currentTutorial.tasks.Cast<IHViewElement>().ToList());
    }*/
    public override async Task<List<IHViewElement>> GetElements()
    {
        //return TutorialPlayModeManager.Instance.currentTutorial.tasks.Cast<IHViewElement>().ToList();
        //return TutorialTaskPresenter.GetAllTutorialTasks().Cast<IHViewElement>().ToList();
        
        var tutorialTasks = TutorialTaskPresenter.GetActiveTasks().ConvertAll(task => IHTask.FromData(task));
        if (tutorialTasks.Count == 0)
        {
            tutorialTasks = TutorialTaskPresenter.GetCompletedTasks().ConvertAll(task => IHTask.FromData(task));
        }
        return tutorialTasks.Cast<IHViewElement>().ToList();
    }
}