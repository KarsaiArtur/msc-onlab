using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

public class IHLeaderboardRow : IHListViewRow
{
    public TutorialTimePresenter TutorialTimePresenter
    {
        get
        {
            return AppInit.Instance.TutorialTimePresenter;
        }
    }
    public TutorialPresenter TutorialPresenter
    {
        get
        {
            return AppInit.Instance.TutorialPresenter;
        }
    }

    [SerializeField] TextMeshProUGUI placementText;
    [SerializeField] TextMeshProUGUI playerNameText;
    [SerializeField] TextMeshProUGUI timeText;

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
        var times = await TutorialTimePresenter.GetTutorialTimeLeaderboard("6ab30604fbc471330eda80a9");
        return times.Cast<IHViewElement>().ToList();
    }

    private void BuildRow(IHTutorialTimeLeaderboardItem item)
    {
        placementText.text = item.rank.ToString() + ".";
        playerNameText.text = string.Join(", ", item.playerNames);
        int minutes = (int)(item.timeInSeconds / 60);
        int seconds = (int)(item.timeInSeconds % 60);
        int milliseconds = (int)((item.timeInSeconds % 1) * 1000);
        timeText.text = $"{minutes:D2}:{seconds:D2}.{milliseconds:D3}";
    }
}
