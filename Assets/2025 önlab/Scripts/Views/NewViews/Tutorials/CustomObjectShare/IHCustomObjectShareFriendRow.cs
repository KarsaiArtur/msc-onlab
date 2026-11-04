using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHCustomObjectShareFriendRow : IHListViewRow
{
    [SerializeField] TextMeshProUGUI userNameText;
    [SerializeField] Button shareButton;
    [SerializeField] Color disabledBackgroundColor;
    [SerializeField] Color disabledContentColor;
    [SerializeField] Image buttonBackgroundImage;
    [SerializeField] Image buttonIconImage;
    [SerializeField] TextMeshProUGUI buttonText;
    [SerializeField] IHAvatarWidget avatarWidget;

    IHShareFriend friend;

    public CustomObjectSharePresenter customObjectSharePresenter
    {
        get
        {
            return AppInit.Instance.CustomObjectSharePresenter;
        }
    }

    void Awake()
    {
        shareButton.onClick.AddListener(ShareWith);
    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHShareFriend friend)
        {
            BuildRow(friend);
        }
        else
        {
            Debug.LogError(
                "IHCustomObjectShareFriendRow csak IHShareFriend elemekkel használható!"
            );
        }
    }

    private void BuildRow(IHShareFriend friend)
    {
        this.friend = friend;

        userNameText.text = friend.userData.name;
        avatarWidget.Initialize(friend.userData);

        shareButton.interactable = !friend.isAlreadyShared;

        if (friend.isAlreadyShared)
        {
            buttonBackgroundImage.color = disabledBackgroundColor;
            buttonIconImage.color = disabledContentColor;
            buttonText.color = disabledContentColor;
        }
    }

    public override async Task<List<IHViewElement>> GetElements()
    {
        var friends = await customObjectSharePresenter.SearchFriends();

        var sharedUsers = customObjectSharePresenter.GetSharedUsers();

        var sharedUserIds = sharedUsers
            .Select(user => user.user._id)
            .ToList();

        return friends
            .Select(friend =>
                IHShareFriend.FromDto(
                    friend,
                    sharedUserIds.Contains(friend._id)
                ) as IHViewElement
            )
            .ToList();
    }

    public override void RowsLoaded(List<IHViewElement> elements) { }

    private void ShareWith()
    {
        customObjectSharePresenter.ShareWith(friend.userData._id);
    }
}