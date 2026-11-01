using Mirror;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHTaskGraphView : InfoHubView
{
    [SerializeField] IHGraphController graphController;
    [SerializeField] Button startButton;
    [SerializeField] Button zoomOutButton;
    [SerializeField] Button zoomInButton;
    [SerializeField] TextMeshProUGUI zoomText;
    [SerializeField] TextMeshProUGUI timerText;

    double startTime = -1;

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
    public TutorialTimePresenter TutorialTimePresenter
    {
        get
        {
            return AppInit.Instance.TutorialTimePresenter;
        }
    }

    private void Awake()
    {
        startButton.onClick.AddListener(graphController.MovePanelToCurrentNode);
        zoomOutButton.onClick.AddListener(graphController.ZoomOut);
        zoomInButton.onClick.AddListener(graphController.ZoomIn);
    }

    public override void BuildView(List<IHViewElement> elements)
    {
        if (elements.All(e => e is IHTutorialTaskGraphList))
        {
            graphController.BuildGraph(elements.Cast<IHTutorialTaskGraphList>().ToList());

            if (TutorialPresenter.GetTutorialMode() == TutorialMode.Editor)
            {
                startButton.GetComponentInChildren<TextMeshProUGUI>().text = "Focus Start";
            }
            else
            {
                startButton.GetComponentInChildren<TextMeshProUGUI>().text = "Focus Active";
            }
        }
        else
        {
            Debug.LogError($"IHTaskGraphView csak IHTutorialTaskGraphList elemekkel használható! ${elements[0].GetType()}");
            return;
        }

        if (TutorialPresenter.GetTutorialMode() == TutorialMode.Editor)
        {
            timerText.gameObject.SetActive(false);
        }
        else
        {
            if (TutorialTaskPresenter.GetActiveTaskIds().Count > 0)
            {
                startTime = TutorialTimePresenter.GetStartTime();
            }
            else
            {
                StopTimer();
            }
        }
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
        ChangeTimer(TutorialTimePresenter.GetFinishTime());
    }

    void OnActiveTaskChanged(ActiveTaskChangedEventArgs args)
    {
        if (!(args.taskIds != null && args.taskIds.Any()))
        {
            StopTimer();
        }
    }

    public override void ReBuildView(List<IHViewElement> elements)
    {

    }

    public override async Task<List<IHViewElement>> GetElements()
    {
        var tasks = TutorialTaskPresenter.GetAllTutorialTasks();
        return tasks.Select((obj) => IHTutorialTaskGraphList.fromDto(obj) as IHViewElement).ToList();
    }

    void OnZoomChanged(float zoom)
    {
        zoomText.text = (zoom * 100).ToString("F0") + "%";
    }

    async void OnTutorialIsCoopChanged(bool isCoop)
    {
        var elements = await GetElements();
        BuildView(elements);
    }

    public override void InitListeners(InfoHub infoHub)
    {
        base.InitListeners(infoHub);

        graphController.OnZoomChanged += OnZoomChanged;

        if (TutorialPresenter.GetTutorialMode() == TutorialMode.Editor)
        {
            TutorialTaskPresenter.AddListenerOnNextTaskIdsChanged(graphController.OnNextTaskIdsChanged);
            TutorialTaskPresenter.AddListenerOnTutorialTaskIsFirstChanged(graphController.OnTutorialTaskIsFirstChanged);
            TutorialTaskPresenter.AddListenerOnAdded(graphController.OnTutorialTaskAdded);
            TutorialTaskPresenter.AddListenerOnRemoved(graphController.OnTutorialTaskRemoved);
            TutorialPresenter.AddListenerOnIsCoopChanged(OnTutorialIsCoopChanged);
        }
        else if (TutorialPresenter.GetTutorialMode() == TutorialMode.Play)
        {
            TutorialTaskPresenter.AddListenerOnActiveTaskChanged(OnActiveTaskChanged);
        }
    }

    public override void DisposeListeners()
    {
        base.DisposeListeners();

        graphController.OnZoomChanged -= OnZoomChanged;

        if (TutorialPresenter.GetTutorialMode() == TutorialMode.Editor)
        {
            TutorialTaskPresenter.RemoveListenerOnNextTaskIdsChanged(graphController.OnNextTaskIdsChanged);
            TutorialTaskPresenter.RemoveListenerOnTutorialTaskIsFirstChanged(graphController.OnTutorialTaskIsFirstChanged);
            TutorialTaskPresenter.RemoveListenerOnAdded(graphController.OnTutorialTaskAdded);
            TutorialTaskPresenter.RemoveListenerOnRemoved(graphController.OnTutorialTaskRemoved);
            TutorialPresenter.RemoveListenerOnIsCoopChanged(OnTutorialIsCoopChanged);

        }
        else if (TutorialPresenter.GetTutorialMode() == TutorialMode.Play)
        {
            TutorialTaskPresenter.RemoveListenerOnActiveTaskChanged(OnActiveTaskChanged);
        }
    }
}