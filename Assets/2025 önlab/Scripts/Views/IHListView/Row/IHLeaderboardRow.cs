using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHLeaderboardRow : IHListViewRow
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

    [SerializeField] TextMeshProUGUI placementText;
    [SerializeField] GameObject playerOne;
    [SerializeField] IHAvatarWidget playerOneAvatar;
    [SerializeField] TextMeshProUGUI playerOneNameText;
    [SerializeField] GameObject playerTwo;
    [SerializeField] IHAvatarWidget playerTwoAvatar;
    [SerializeField] TextMeshProUGUI playerTwoNameText;
    [SerializeField] TextMeshProUGUI timeText;
    [SerializeField] GameObject selectedFrame;
    [SerializeField] Image rankBackground;
    [SerializeField] SwitchViewButton compareViewButton;

    void Awake()
    {

    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHTutorialTimeLeaderboardItem item)
        {
            BuildRow(item);
        }
        else
        {
            Debug.LogError("IHLeaderboardRow csak IHTutorialTimeLeaderboardItem elemekkel használható!");
        }
    }

    private void BuildRow(IHTutorialTimeLeaderboardItem item)
    {
        var tutorial = new IHTutorial(null, null, true)
        {
            id = item.tutorialId
        };
        var tutorialTime = new IHTutorialTimeCompareItem()
        {
            tutorialTimeId = item.tutorialTimeId
        };

        compareViewButton.SetparamElements(new List<IHViewElement>() { tutorial, tutorialTime });

        placementText.text = item.rank.ToString() + ".";

        playerOneNameText.text = item.players[0].name;
        playerOneAvatar.Initialize(item.players[0]);

        if (item.players.Count == 1)
        {
            playerTwo.SetActive(false);

        }
        else
        {
            playerTwoNameText.text = item.players[1].name;
            playerTwoAvatar.Initialize(item.players[1]);
        }

        int minutes = (int)(item.timeInSeconds / 60);
        int seconds = (int)(item.timeInSeconds % 60);
        int milliseconds = (int)((item.timeInSeconds % 1) * 1000);
        timeText.text = $"{minutes:D2}:{seconds:D2}.{milliseconds:D3}";

        var currentPlayerId = PlayerPresenter.GetCurrentPlayer().id;
        selectedFrame.SetActive(item.players.Any(p => p._id == currentPlayerId));

        if (item.rank == 1)
        {
            var color = new Color(1f, 0.84f, 0f);
            color.a = 1;
            rankBackground.color = color;
        }
        else if (item.rank == 2)
        {
            var color = Color.gray;
            color.a = 1;
            rankBackground.color = color;
        }
        else if (item.rank == 3)
        {
            var color = new Color(0.8f, 0.5f, 0.2f);
            color.a = 1;
            rankBackground.color = color;
        }
    }

    public override Task<List<IHViewElement>> GetElements()
    {
        return null;
    }
}
