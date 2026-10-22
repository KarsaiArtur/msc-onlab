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
    [SerializeField] TextMeshProUGUI playerNameText;
    [SerializeField] TextMeshProUGUI timeText;
    [SerializeField] GameObject selectedFrame;
    [SerializeField] Image rankBackground;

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

    public async override Task<List<IHViewElement>> GetElements()
    {
        /*var times = await TutorialTimePresenter.GetTutorialTimeLeaderboard("6ab30604fbc471330eda80a9");
        return times.Cast<IHViewElement>().ToList();*/
        return null;
    }

    private void BuildRow(IHTutorialTimeLeaderboardItem item)
    {
        placementText.text = item.rank.ToString() + ".";

        playerNameText.text = string.Join(", ", item.playerNames);

        int minutes = (int)(item.timeInSeconds / 60);
        int seconds = (int)(item.timeInSeconds % 60);
        int milliseconds = (int)((item.timeInSeconds % 1) * 1000);
        timeText.text = $"{minutes:D2}:{seconds:D2}.{milliseconds:D3}";

        var currentPlayerId = PlayerPresenter.GetCurrentPlayer().id;
        selectedFrame.SetActive(item.playerIds.Contains(currentPlayerId));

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
}
