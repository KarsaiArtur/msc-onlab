using DG.Tweening;
using System.Collections.Generic;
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

    [SerializeField] TextMeshProUGUI ownPlayerNamesText;
    [SerializeField] TextMeshProUGUI comparePlayerNamesText;
    [SerializeField] TextMeshProUGUI ownTimeText;
    [SerializeField] TextMeshProUGUI compareTimeText;
    [SerializeField] IHListView ownTaskTimeList;
    [SerializeField] IHListView compareTaskTimeList;
    [SerializeField] GameObject compareWithSwitch;
    [SerializeField] Button compareWithSwitchButton;
    [SerializeField] TextMeshProUGUI bestTimeLabel;
    [SerializeField] TextMeshProUGUI medianTimeLabel;
    [SerializeField] Color disabledContentColor;

    bool isCompareWithBest = true;
    string tutorialId;

    void Awake()
    {
        compareWithSwitchButton.onClick.AddListener(ToggleCompareWith);
    }

    public override async void ReBuildView(List<IHViewElement> elementList)
    {
        
    }

    public override void BuildView(List<IHViewElement> elements)
    {
        ChangeCompareWithSwitch(false);
        BuildOwnStats();
    }

    async void BuildOwnStats()
    {
        var timeCompare = await TutorialTimePresenter.GetTutorialTimegetComparisonOwn("6ab30604fbc471330eda80a9");
        int minutes = (int)(timeCompare.timeInSeconds / 60);
        int seconds = (int)(timeCompare.timeInSeconds % 60);
        int milliseconds = (int)((timeCompare.timeInSeconds % 1) * 1000);
        ownTimeText.text = $"{minutes:D2}:{seconds:D2}.{milliseconds:D3}";

        if (timeCompare.playerNames.Count > 1)
        {
            var currentPlayerName = PlayerPresenter.GetCurrentPlayer().name;
            timeCompare.playerNames.Remove(currentPlayerName);
            ownPlayerNamesText.text = "Your time with: " + string.Join(", ", timeCompare.playerNames);
        }

        ownTaskTimeList.BuildView(timeCompare.taskTimes.ConvertAll(x => (IHViewElement)x));
    }

    async void BuildCompareWithStats()
    {
        double timeInSeconds = 0;
        List<IHTaskTime> taskTimes = new List<IHTaskTime>();

        if (isCompareWithBest)
        {
            var timeCompare = await TutorialTimePresenter.GetTutorialTimegetComparisonBest("6ab30604fbc471330eda80a9");
            timeInSeconds = timeCompare.timeInSeconds;
            taskTimes = timeCompare.taskTimes;
            comparePlayerNamesText.text = "Compared to: " + string.Join(", ", timeCompare.playerNames);
        }
        else
        {
            var timeCompare = await TutorialTimePresenter.GetTutorialTimegetComparisonMedian("6ab30604fbc471330eda80a9");
            timeInSeconds = timeCompare.timeInSeconds;
            taskTimes = timeCompare.taskTimes;
            comparePlayerNamesText.text = "Compared to: Median";
        }

        int minutes = (int)(timeInSeconds / 60);
        int seconds = (int)(timeInSeconds % 60);
        int milliseconds = (int)((timeInSeconds % 1) * 1000);
        compareTimeText.text = $"{minutes:D2}:{seconds:D2}.{milliseconds:D3}";

        compareTaskTimeList.BuildView(taskTimes.ConvertAll(x => (IHViewElement)x));
    }

    private void ChangeCompareWithSwitch(bool useAnimation = true)
    {
        var pos = isCompareWithBest ? -50 : 50;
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