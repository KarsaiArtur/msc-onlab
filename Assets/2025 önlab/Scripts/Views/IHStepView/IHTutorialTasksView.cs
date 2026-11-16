using Mirror;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHTutorialTasksView : IHStepView
{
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
    public TutorialTimePresenter TutorialTimePresenter
    {
        get
        {
            return AppInit.Instance.TutorialTimePresenter;
        }
    }
    public PlayerPresenter PlayerPresenter
    {
        get
        {
            return AppInit.Instance.PlayerPresenter;
        }
    }
    public PartyPresenter PartyPresenter
    {
        get
        {
            return AppInit.Instance.PartyPresenter;
        }
    }

    [SerializeField] Image targetImage;
    [SerializeField] Color disabledButtonColor;
    [SerializeField] Color disabledTextColor;
    [SerializeField] Color enabledButtonColor;
    [SerializeField] Image tutorialCompletedIcon;
    [SerializeField] TextMeshProUGUI timerText;

    string currentTaskId;
    double startTime = -1;
    PartyRole currentPlayerRole;

    void Awake()
    {
        doneButton.onClick.AddListener(() => TaskDone());
        backwardButton.onClick.AddListener(() => Step(-1));
        forwardButton.onClick.AddListener(() => Step(1));
        currentPlayerRole = PartyPresenter.GetPartyMembers().FirstOrDefault(p => p.id == PlayerPresenter.GetCurrentPlayer().id).role;
    }

    public override void BuildView(List<IHViewElement> elements)
    {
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
            StopTimer();
            tutorialCompletedIcon.gameObject.SetActive(true);
        }

        BuildStep();
    }

    private void Update()
    {
        if (startTime != -1)
        {
            ChangeTimer(NetworkTime.time - startTime);
        }
    }

    void ChangeTimer(double time)
    {
        int minutes = (int)(time / 60);
        int seconds = (int)(time % 60);
        int milliseconds = (int)((time % 1) * 1000);
        timerText.text = $"{minutes:D2}:{seconds:D2}.{milliseconds:D3}";
    }

    void StopTimer()
    {
        startTime = -1;
        ChangeTimer(TutorialTimePresenter.GetTaskTimeById(currentTaskId));
    }

    void Step(int stepCount)
    {
        currentTaskId = TutorialTaskPresenter.GetAdjacentTaskId(currentTaskId, stepCount);
        TutorialTaskPresenter.SetCurrentTask(currentTaskId);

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
        doneButton.gameObject.SetActive(currentTask.isActive && currentPlayerRole != PartyRole.Teacher);
        completedIcon.gameObject.SetActive(currentTask.isCompleted && !currentTask.isActive);
        tutorialCompletedIcon.gameObject.SetActive(currentTask.isTutorialCompleted);
        DisableButton(doneButton, (currentTask.isReady && !currentTask.isCompleted));

        if (currentTask.isActive)
        {
            startTime = TutorialTimePresenter.GetLatestTaskStartTime(currentTask.taskPlayerType);
        }
        else
        {
            StopTimer();
        }
    }

    public override async Task<List<IHViewElement>> GetElements()
    {
        var tutorialTasks = TutorialTaskPresenter.GetActiveTasks().ConvertAll(task => IHTask.FromDto(task));
        if (tutorialTasks.Count == 0)
        {
            tutorialTasks = TutorialTaskPresenter.GetCompletedTasks().ConvertAll(task => IHTask.FromDto(task));
        }
        return tutorialTasks.Cast<IHViewElement>().ToList();
    }
}