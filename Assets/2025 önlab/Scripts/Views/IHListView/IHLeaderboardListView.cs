using DG.Tweening;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHLeaderboardListView : IHListView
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

    [SerializeField] SwitchViewButton compareSwitchViewButton;
    [SerializeField] GameObject showAllSwitch;
    [SerializeField] Button showAllSwitchButton;
    [SerializeField] TextMeshProUGUI showAllLabel;
    [SerializeField] TextMeshProUGUI showOwnLabel;
    [SerializeField] GameObject orderSwitch;
    [SerializeField] Button orderSwitchButton;
    [SerializeField] TextMeshProUGUI orderByTimeLabel;
    [SerializeField] TextMeshProUGUI orderByDateLabel;
    [SerializeField] Color disabledContentColor;

    IHTutorial tutorial;
    bool showAll = true;
    bool orderByTime = true;
    List<TutorialTimeLeaderboardItemDto> tutorialTimes = null;

    private void Awake()
    {
        showAllSwitchButton.onClick.AddListener(ToggleShowAll);
        orderSwitchButton.onClick.AddListener(ToggleOrder);
    }

    public async override void BuildView(List<IHViewElement> elementList)
    {
        base.BuildView(null);

        
        if (tutorial == null)
        {
            if (elementList.All(e => e is IHTutorial))
            {
                if (elementList.Count != 0)
                {
                    tutorial = elementList[0] as IHTutorial;
                }
            }
            else
            {
                Debug.LogError($"IHLeaderboardListView csak IHTutorial elemekkel használható! ${elementList[0].GetType()}");
                return;
            }
        }

        if (tutorialTimes == null)
            tutorialTimes = await TutorialTimePresenter.GetTutorialTimeLeaderboard(tutorial.id);

        var newTutorialTimes = new List<IHTutorialTimeLeaderboardItem>(tutorialTimes.Select(x => IHTutorialTimeLeaderboardItem.FromDto(x)));
        newTutorialTimes = newTutorialTimes.Select(x => { x.tutorialId = tutorial.id; return x; }).ToList();

        if (!showAll)
        {
            var playerId = PlayerPresenter.GetCurrentPlayer().id;
            newTutorialTimes = newTutorialTimes.Where(x => x.players.Any(p => p._id == playerId)).ToList();
        }

        if (!orderByTime)
            newTutorialTimes = newTutorialTimes.OrderBy(x => x.createdAt).ToList();

        compareSwitchViewButton.SetparamElements(new List<IHViewElement>() { tutorial });

        ChangeShowAllSwitch(false);
        ChangeOrderSwitch(false);

        base.BuildView(newTutorialTimes.Cast<IHViewElement>().ToList());
    }

    public async override void ReBuildView(List<IHViewElement> elementList)
    {
        BuildView(elementList);
    }

    private void ToggleShowAll()
    {
        showAll = !showAll;
        ChangeShowAllSwitch(true);
        ReBuildView(new List<IHViewElement>());
    }

    private void ToggleOrder()
    {
        orderByTime = !orderByTime;
        ChangeOrderSwitch(true);
        ReBuildView(new List<IHViewElement>());
    }

    private void ChangeShowAllSwitch(bool useAnimation = true)
    {
        var pos = showAll ? -50 : 50;
        showAllSwitch.transform.DOLocalMoveX(pos, useAnimation ? 0.2f : 0f);

        showOwnLabel.color = !showAll ? Color.white : disabledContentColor;
        showAllLabel.color = showAll ? Color.white : disabledContentColor;
    }

    private void ChangeOrderSwitch(bool useAnimation = true)
    {
        var pos = orderByTime ? -50 : 50;
        orderSwitch.transform.DOLocalMoveX(pos, useAnimation ? 0.2f : 0f);

        orderByDateLabel.color = !orderByTime ? Color.white : disabledContentColor;
        orderByTimeLabel.color = orderByTime ? Color.white : disabledContentColor;
    }
}
