using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class IHTaskNode : MonoBehaviour, IDragHandler
{
    public TutorialPresenter TutorialPresenter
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

    [SerializeField] private Button inButton;
    [SerializeField] private Button outButton;
    [SerializeField] private Image inButtonImage;
    [SerializeField] private Image outButtonImage;
    [SerializeField] private SwitchViewButton detailButton;
    [SerializeField] private Button stepViewButton;
    [SerializeField] private SwitchViewButton stepViewSwitchButton;
    [SerializeField] private Button doneButton;
    [SerializeField] private Image doneImage;
    [SerializeField] private Image borderImage;
    [SerializeField] private Image inButtonBorderImage;
    [SerializeField] private Image outButtonBorderImage;
    [SerializeField] private TextMeshProUGUI title;
    [SerializeField] private TextMeshProUGUI description;

    public RectTransform InButtonRect => inButton.GetComponent<RectTransform>();
    public RectTransform OutButtonRect => outButton.GetComponent<RectTransform>();
    private RectTransform rectTransform;

    public IHTutorialTaskGraphList Task { get; private set; }

    Color baseInColour;
    Color baseOutColour;
    Color baseBorderColour;
    Color highlightedColour;
    [SerializeField] private Color borderOneColour;
    [SerializeField] private Color borderTwoColour;

    bool isTeacher = false;

    private void Awake()
    {
        if (TutorialPresenter.GetTutorialMode() == TutorialMode.Editor)
        {
            rectTransform = GetComponent<RectTransform>();

            if (inButton != null)
            {
                inButton.onClick.AddListener(OnInClicked);
                stepViewSwitchButton.gameObject.SetActive(false);
            }
            outButton.onClick.AddListener(OnOutClicked);

        }
        else
        {
            if (inButton != null)
            {
                inButton.enabled = false;
                detailButton.gameObject.SetActive(false);
            }
            outButton.enabled = false;
        }
    }

    public void Initialize(IHTutorialTaskGraphList task, bool isTeacher)
    {
        Task = task;
        this.isTeacher = isTeacher;

        ColorUtility.TryParseHtmlString("#FFFF00", out highlightedColour);

        if (task.TaskId == "start" || task.TaskId == "start2")
        {
            ColorUtility.TryParseHtmlString("#1A6C4B", out baseOutColour);
            return;
        }

        ColorUtility.TryParseHtmlString("#367DDD", out baseBorderColour);

        title.text = task.Title;
        description.text = task.Description;

        doneImage.gameObject.SetActive(false);
        doneButton.gameObject.SetActive(false);

        InitListeners();

        if (TutorialPresenter.GetTutorialMode() == TutorialMode.Editor)
        {
            ColorUtility.TryParseHtmlString("#88BCFB", out baseInColour);
            ColorUtility.TryParseHtmlString("#224984", out baseOutColour);

            var taskDto = AppInit.Instance.TutorialTaskPresenter.GetTutorialTaskById(task.TaskId);
            var taskList = IHTutorialTaskList.fromData(taskDto, false, task.IsFirst);
            detailButton.SetparamElements(new List<IHViewElement>() { taskList });
        }
        else
        {
            if (!isTeacher)
            {
                doneButton.onClick.AddListener(TaskDone);
            }

            doneImage.gameObject.SetActive(Task.IsCompleted);
            doneButton.gameObject.SetActive(Task.IsReady && Task.IsActive && !isTeacher);
            borderImage.color = Task.IsActive ? highlightedColour : baseBorderColour;
            stepViewSwitchButton.gameObject.SetActive(Task.IsActive);
            stepViewButton.onClick.AddListener(() =>
            {
                TutorialTaskPresenter.SetCurrentTask(Task.TaskId);
            });
        }

        ChangeBorderColour();
    }

    void TaskDone()
    {
        TutorialNetworkSync.CmdChangeActiveTask(Task.TaskId);
    }

    private void OnInClicked()
    {
        IHGraphController.Instance.SelectIn(this);
    }

    private void OnOutClicked()
    {
        IHGraphController.Instance.SelectOut(this);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (TutorialPresenter.GetTutorialMode() == TutorialMode.Editor)
            rectTransform.anchoredPosition += eventData.delta;
    }

    public void ChangeButtonColour(bool isFrom, bool isHighlighted)
    {
        if (isFrom)
        {
            outButtonImage.color = isHighlighted ? highlightedColour : baseOutColour;
        }
        else
        {
            inButtonImage.color = isHighlighted ? highlightedColour : baseInColour;
        }
    }

    public void ChangeBorderColour()
    {
        if (Task.TaskId == "start" || Task.TaskId == "start2")
            return;

        var taskPlayerType = TutorialTaskPresenter.GetTutorialTaskById(Task.TaskId).taskPlayerType;
        Task.TaskPlayerType = taskPlayerType;

        if (taskPlayerType == CoopTaskPlayerType.PLAYER_ONE)
        {
            borderImage.color = borderImage.color == highlightedColour ? highlightedColour : borderOneColour;
            inButtonBorderImage.color = borderOneColour;
            outButtonBorderImage.color = borderOneColour;
        }
        else if (TutorialPresenter.GetTutorial().isCoop && taskPlayerType == CoopTaskPlayerType.PLAYER_TWO)
        {
            borderImage.color = borderImage.color == highlightedColour ? highlightedColour : borderTwoColour;
            inButtonBorderImage.color = borderTwoColour;
            outButtonBorderImage.color = borderTwoColour;
        }
        else
        {
            borderImage.color = borderImage.color == highlightedColour ? highlightedColour : baseBorderColour;
            inButtonBorderImage.color = baseBorderColour;
            outButtonBorderImage.color = baseBorderColour;
        }
    }

    void OnActiveTaskChanged(ActiveTaskChangedEventArgs args)
    {
        if (args.prevTaskId == Task.TaskId)
        {
            doneImage.gameObject.SetActive(true);
            Task.IsActive = false;
        }

        if (args.taskIds != null && args.taskIds.Contains(Task.TaskId))
        {
            borderImage.color = highlightedColour;

            stepViewSwitchButton.gameObject.SetActive(true);
            var tutorialTasks = TutorialTaskPresenter.GetActiveTasks().ConvertAll(task => IHTask.FromDto(task));
            stepViewSwitchButton.SetparamElements(tutorialTasks.Cast<IHViewElement>().ToList());
            Task.IsActive = true;
        }
        else
        {
            doneButton.gameObject.SetActive(false);
            Task.IsActive = false;
            if (Task.TaskPlayerType == CoopTaskPlayerType.PLAYER_ONE)
                borderImage.color = borderOneColour;
            else if (Task.TaskPlayerType == CoopTaskPlayerType.PLAYER_TWO)
                borderImage.color = borderTwoColour;
            else
                borderImage.color = baseBorderColour;
        }
    }

    void OnTaskCompletionChanged(TaskCompletionChangedEventArgs args)
    {
        if (args.taskId == Task.TaskId && args.isChanged && !isTeacher)
        {
            doneButton.gameObject.SetActive(args.isReady && Task.IsActive);
        }
    }

    void OnTaskNameChanged(TutorialTaskNameChangedEventArgs args)
    {
        if (args.taskId == Task.TaskId)
        {
            Task.Title = args.newName;
            title.text = args.newName;
        }
    }

    void OnTaskDescriptionChanged(TutorialTaskDescriptionChangedEventArgs args)
    {
        if (args.taskId == Task.TaskId)
        {
            Task.Description = args.newDescription;
            description.text = args.newDescription;
        }
    }

    void InitListeners()
    {
        if (TutorialPresenter.GetTutorialMode() == TutorialMode.Editor)
        {
            TutorialTaskPresenter.AddListenerOnTutorialTaskNameChanged(OnTaskNameChanged);
            TutorialTaskPresenter.AddListenerOnTutorialTaskDescriptionChanged(OnTaskDescriptionChanged);
        }
        else
        {
            TutorialTaskPresenter.AddListenerOnActiveTaskChanged(OnActiveTaskChanged);
            TutorialTaskPresenter.AddListenerOnTaskCompletionChanged(OnTaskCompletionChanged);
        }
    }

    void OnDestroy()
    {
        TutorialTaskPresenter.RemoveListenerOnActiveTaskChanged(OnActiveTaskChanged);
        TutorialTaskPresenter.RemoveListenerOnTaskCompletionChanged(OnTaskCompletionChanged);
        TutorialTaskPresenter.RemoveListenerOnTutorialTaskNameChanged(OnTaskNameChanged);
        TutorialTaskPresenter.RemoveListenerOnTutorialTaskDescriptionChanged(OnTaskDescriptionChanged);
    }
}