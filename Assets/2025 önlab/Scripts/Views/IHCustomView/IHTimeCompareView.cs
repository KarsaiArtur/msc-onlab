using DG.Tweening;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHTimeCompareView : InfoHubView
{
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

    [SerializeField] SwitchViewButton leaderboardSwitchViewButton;
    [SerializeField] GameObject withPlayerPanel;
    [SerializeField] IHAvatarWidget withPlayerAvatar;
    [SerializeField] TextMeshProUGUI withPlayerNameText;
    [SerializeField] GameObject comparePlayerOnePanel;
    [SerializeField] IHAvatarWidget comparePlayerOneAvatar;
    [SerializeField] TextMeshProUGUI comparePlayerOneNameText;
    [SerializeField] GameObject comparePlayerTwoPanel;
    [SerializeField] IHAvatarWidget comparePlayerTwoAvatar;
    [SerializeField] TextMeshProUGUI comparePlayerTwoNameText;
    [SerializeField] TextMeshProUGUI ownTimeText;
    [SerializeField] TextMeshProUGUI compareTimeText;
    [SerializeField] IHListView ownTaskTimeList;
    [SerializeField] IHListView compareTaskTimeList;
    [SerializeField] GameObject compareWithSwitchPanel;
    [SerializeField] GameObject compareWithSwitch;
    [SerializeField] Button compareWithSwitchButton;
    [SerializeField] TextMeshProUGUI bestTimeLabel;
    [SerializeField] TextMeshProUGUI medianTimeLabel;
    [SerializeField] Color disabledContentColor;

    IHTutorial tutorial;
    IHTutorialTimeCompareItem compareItem;
    bool isCompareWithBest = true;

    void Awake()
    {
        compareWithSwitchButton.onClick.AddListener(ToggleCompareWith);
    }

    public override async void ReBuildView(List<IHViewElement> elementList)
    {

    }

    public override void BuildView(List<IHViewElement> elements)
    {
        tutorial = null;

        if (elements.Count != 0 &&elements[0] is IHTutorial)
        {
            tutorial = elements[0] as IHTutorial;

            if (elements.Count > 1 && elements[1] is IHTutorialTimeCompareItem)
            {
                compareItem = elements[1] as IHTutorialTimeCompareItem;
            }
        }
        else
        {
            Debug.LogError($"IHTimeCompareView csak IHTutorial elemekkel használható! ${elements[0].GetType()}");
            return;
        }

        leaderboardSwitchViewButton.SetparamElements(new List<IHViewElement>() { tutorial });

        ChangeCompareWithSwitch(false);
        BuildOwnStats();
    }

    async void BuildOwnStats()
    {
        var timeCompareDto = await TutorialTimePresenter.GetTutorialTimeComparisonOwn(tutorial.id);
        if (timeCompareDto == null)
            return;

        var timeCompare = IHTutorialTimeCompareItem.FromDto(timeCompareDto);

        int minutes = (int)(timeCompare.timeInSeconds / 60);
        int seconds = (int)(timeCompare.timeInSeconds % 60);
        int milliseconds = (int)((timeCompare.timeInSeconds % 1) * 1000);
        ownTimeText.text = $"{minutes:D2}:{seconds:D2}.{milliseconds:D3}";

        if (timeCompare.players.Count == 1)
        {
            withPlayerPanel.SetActive(false);
        }
        else
        {
            var currentPlayerId = PlayerPresenter.GetCurrentPlayer().id;
            timeCompare.players.Remove(timeCompare.players.FirstOrDefault(p => p._id == currentPlayerId));
            withPlayerNameText.text = timeCompare.players[0].name;
            withPlayerAvatar.Initialize(timeCompare.players[0]);
        }

        ownTaskTimeList.BuildView(timeCompare.taskTimes.ConvertAll(x => (IHViewElement)x));
    }

    async void BuildCompareWithStats()
    {
        if (tutorial == null)
            return;

        double timeInSeconds = 0;
        List<IHTaskTime> taskTimes = new List<IHTaskTime>();
        TutorialTimeCompareItemDto timeCompareDto = null;

        if (compareItem != null)
        {
            timeCompareDto = await TutorialTimePresenter.GetTutorialTimeComparisonById(tutorial.id, compareItem.tutorialTimeId);
            compareWithSwitchPanel.SetActive(false);
        }
        else if (isCompareWithBest)
        {
            timeCompareDto = await TutorialTimePresenter.GetTutorialTimeComparisonBest(tutorial.id);
        }
        else
        {
            timeCompareDto = await TutorialTimePresenter.GetTutorialTimeComparisonMedian(tutorial.id);
        }

        if (timeCompareDto == null)
            return;

        var timeCompare = IHTutorialTimeCompareItem.FromDto(timeCompareDto);

        timeInSeconds = timeCompare.timeInSeconds;
        taskTimes = timeCompare.taskTimes;

        if (isCompareWithBest || compareItem != null)
        {
            comparePlayerOnePanel.SetActive(true);
            comparePlayerOneNameText.text = timeCompare.players[0].name;
            comparePlayerOneAvatar.Initialize(timeCompare.players[0]);

            if (timeCompare.players.Count == 1)
            {
                comparePlayerTwoPanel.SetActive(false);
            }
            else
            {
                comparePlayerTwoPanel.SetActive(true);
                comparePlayerOneNameText.text = timeCompare.players[1].name;
                comparePlayerOneAvatar.Initialize(timeCompare.players[1]);
            }
        }
        else
        {
            comparePlayerOnePanel.SetActive(false);
            comparePlayerTwoPanel.SetActive(false);
        }

        int minutes = (int)(timeInSeconds / 60);
        int seconds = (int)(timeInSeconds % 60);
        int milliseconds = (int)((timeInSeconds % 1) * 1000);
        compareTimeText.text = $"{minutes:D2}:{seconds:D2}.{milliseconds:D3}";

        compareTaskTimeList.BuildView(taskTimes.ConvertAll(x => (IHViewElement)x));
    }

    private void ChangeCompareWithSwitch(bool useAnimation = true)
    {
        var pos = isCompareWithBest ? -40 : 40;
        compareWithSwitch.transform.DOLocalMoveX(pos, useAnimation ? 0.2f : 0f);

        medianTimeLabel.color = !isCompareWithBest ? Color.white : disabledContentColor;
        bestTimeLabel.color = isCompareWithBest ? Color.white : disabledContentColor;

        BuildCompareWithStats();
    }

    private void ToggleCompareWith()
    {
        isCompareWithBest = !isCompareWithBest;
        ChangeCompareWithSwitch(true);
    }

    public override void InitListeners(InfoHub infoHub)
    {
        
    }

    public override void DisposeListeners()
    {
        
    }
}