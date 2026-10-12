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
        }
    }
}