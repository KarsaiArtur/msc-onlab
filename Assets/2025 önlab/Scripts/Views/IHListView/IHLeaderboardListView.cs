using DG.Tweening;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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

    [SerializeField] GameObject showAllSwitch;
    [SerializeField] Button showAllSwitchButton;
    [SerializeField] TextMeshProUGUI showAllLabel;
    [SerializeField] TextMeshProUGUI showOwnLabel;
    [SerializeField] GameObject orderSwitch;
    [SerializeField] Button orderSwitchButton;
    [SerializeField] TextMeshProUGUI orderByTimeLabel;
    [SerializeField] TextMeshProUGUI orderByDateLabel;
    [SerializeField] Color disabledContentColor;

    bool showAll = false;
    bool orderByTime = true;
    List<IHTutorialTimeLeaderboardItem> tutorialTimes = null;

    private void Awake()
    {
        showAllSwitchButton.onClick.AddListener(ToggleShowAll);
        orderSwitchButton.onClick.AddListener(ToggleOrder);
    }

    public override void BuildView(List<IHViewElement> elementList)
    {
        ChangeShowAllSwitch(false);
        ChangeOrderSwitch(false);

        base.BuildView(elementList);
    }

    public async override void ReBuildView(List<IHViewElement> elementList)
    {
        var elements = await GetElements();
        BuildView(elements);
    }

    public async override Task<List<IHViewElement>> GetElements()
    {
        if (tutorialTimes == null)
            tutorialTimes = await TutorialTimePresenter.GetTutorialTimeLeaderboard("6ab30604fbc471330eda80a9");

        var newTutorialTimes = new List<IHTutorialTimeLeaderboardItem>(tutorialTimes);

        //if (!showAll)
            //newTutorialTimes = tutorialTimes.Where(x => x.PlayerId == PlayerPresenter.Player.Id).ToList();)

        return tutorialTimes.Cast<IHViewElement>().ToList();
    }

    private void ToggleShowAll()
    {
        showAll = !showAll;
        ChangeShowAllSwitch(true);
    }

    private void ToggleOrder()
    {
        orderByTime = !orderByTime;
        ChangeOrderSwitch(true);
    }

    private void ChangeShowAllSwitch(bool useAnimation = true)
    {
        var pos = showAll ? -50 : 50;
        showAllSwitch.transform.DOLocalMoveX(pos, useAnimation ? 0.2f : 0f);

        showOwnLabel.color = !showAll ? Color.white : disabledContentColor;
        showAllLabel.color = showAll ? Color.white : disabledContentColor;

        ReBuildView(new List<IHViewElement>());
    }

    private void ChangeOrderSwitch(bool useAnimation = true)
    {
        var pos = orderByTime ? -50 : 50;
        orderSwitch.transform.DOLocalMoveX(pos, useAnimation ? 0.2f : 0f);

        orderByDateLabel.color = !orderByTime ? Color.white : disabledContentColor;
        orderByTimeLabel.color = orderByTime ? Color.white : disabledContentColor;

        ReBuildView(new List<IHViewElement>());
    }
}
