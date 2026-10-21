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

    [SerializeField] TextMeshProUGUI ownTimeText;
    [SerializeField] TextMeshProUGUI compareTimeText;
    [SerializeField] GameObject compareWithSwitch;
    [SerializeField] Button compareWithSwitchButton;
    [SerializeField] TextMeshProUGUI bestTimeLabel;
    [SerializeField] TextMeshProUGUI averageTimeLabel;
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
        BuildCompareWithStats();
        /*TimeCompareDto timeCompare = TutorialTimerPresenter.GetOwnTime(tutorialId);
        int minutes = (int)(timeCompare.timeInSeconds / 60);
        int seconds = (int)(timeCompare.timeInSeconds % 60);
        int milliseconds = (int)((timeCompare.timeInSeconds % 1) * 1000);
        ownTimeText.text = $"{minutes:D2}:{seconds:D2}.{milliseconds:D3}";*/
    }

    void BuildCompareWithStats()
    {
        /*TimeCompareDto timeCompare = TutorialTimerPresenter.GetCompareTime(tutorialId, isCompareWithBest);
        int minutes = (int)(timeCompare.timeInSeconds / 60);
        int seconds = (int)(timeCompare.timeInSeconds % 60);
        int milliseconds = (int)((timeCompare.timeInSeconds % 1) * 1000);
        compareTimeText.text = $"{minutes:D2}:{seconds:D2}.{milliseconds:D3}";*/
    }

    private void ChangeCompareWithSwitch(bool useAnimation = true)
    {
        var pos = isCompareWithBest ? 20 : -20;
        compareWithSwitch.transform.DOLocalMoveX(pos, useAnimation ? 0.2f : 0f);

        averageTimeLabel.color = isCompareWithBest ? Color.white : disabledContentColor;
        bestTimeLabel.color = !isCompareWithBest ? Color.white : disabledContentColor;
    }

    private void ToggleCompareWith()
    {
        isCompareWithBest = !isCompareWithBest;
        ChangeCompareWithSwitch(true);
        BuildCompareWithStats();
    }

    public override void InitListeners(InfoHub infoHub)
    {
        
    }

    public override void DisposeListeners()
    {
        
    }
}