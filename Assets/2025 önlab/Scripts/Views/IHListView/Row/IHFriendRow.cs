using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHFriendRow : IHListViewRow
{
    [SerializeField] TextMeshProUGUI friendName;
    [SerializeField] Button removeFriendButton;
    public FriendsPresenter FriendsPresenter
    {
        get
        {
            return AppInit.Instance.FriendsPresenter;
        }
    }
    private string playerId;
    void Awake()
    {
        removeFriendButton.onClick.AddListener(async () =>
        {
            await RemoveFriend();
        });
    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHFriend friend)
        {
            playerId = friend.id;
            BuildRow(friend);
        }
        else
        {
            Debug.LogError("IHTestRow csak IHTutorialObject elemekkel használható!");
        }
    }

    private async Task RemoveFriend()
    {
        await FriendsPresenter.RemoveFriend(playerId);
    }

    public async override Task<List<IHViewElement>> GetElements()
    {
        return (await FriendsPresenter.GetFriends()).ConvertAll(obj => IHFriend.CreateFromFriendDto(obj) as IHViewElement);
    }

    private void BuildRow(IHFriend friend)
    {
        friendName.text = friend.name;
    }
}
