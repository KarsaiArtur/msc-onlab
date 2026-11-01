using Mirror;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHTutorialPlayModeView : InfoHubView
{
    [SerializeField] TextMeshProUGUI titleText;
    [SerializeField] TextMeshProUGUI descriptionText;
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] TextMeshProUGUI lastModifiedText;
    [SerializeField] Button exitButton;
    public TutorialPresenter tutorialPresenter 
    {
        get
        {
            return AppInit.Instance.TutorialPresenter;
        }
    }
    public TutorialTaskPresenter tutorialTaskPresenter 
    {
        get
        {
            return AppInit.Instance.TutorialTaskPresenter;
        }
    }
    public TutorialTimePresenter tutorialTimePresenter
    {
        get
        {
            return AppInit.Instance.TutorialTimePresenter;
        }
    }
    double startTime = -1;

    void Awake()
    {
        exitButton.onClick.AddListener(Exit);
    }

    public override void BuildView(List<IHViewElement> elements)
    {
        var selectedTutorial = tutorialPresenter.GetTutorial();
        var tutorialTasks = tutorialTaskPresenter.GetAllTutorialTasks();

        titleText.text = selectedTutorial.title;
        descriptionText.text = selectedTutorial.description;
        lastModifiedText.text = selectedTutorial.localLastModifiedAt?.ToString("yyyy.MM.dd. HH:mm");

        if (tutorialTaskPresenter.GetActiveTaskIds().Count > 0)
        {
            startTime = tutorialTimePresenter.GetStartTime();
        }
        else
        {
            StopTimer();
        }
    }

    private void Exit()
    {
        ObjectManager.Instance.ClearAllObjects();
        PartyLeaveManager.Leave();
    }

    public override void ReBuildView(List<IHViewElement> elements)
    {
        BuildView(elements);
    }

    private void Update()
    {
        if (startTime != -1)
        {
            ChangeTimer(NetworkTime.time - startTime);
        }
    }

    void OnActiveTaskChanged(ActiveTaskChangedEventArgs args)
    {
        if (!(args.taskIds != null && args.taskIds.Any()))
        {
            StopTimer();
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
        ChangeTimer(tutorialTimePresenter.GetFinishTime());
    }

    public override void InitListeners(InfoHub infoHub)
    {
        base.InitListeners(infoHub);

        tutorialTaskPresenter.AddListenerOnActiveTaskChanged(OnActiveTaskChanged);
    }

    public override void DisposeListeners()
    {
        base.DisposeListeners();

        tutorialTaskPresenter.RemoveListenerOnActiveTaskChanged(OnActiveTaskChanged);
    }
}
