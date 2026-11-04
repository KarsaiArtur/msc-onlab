using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHTutorialShareFriendRow : IHListViewRow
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

    public TutorialSharePresenter tutorialSharePresenter
    {
        get
        {
            return AppInit.Instance.TutorialSharePresenter;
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
            Debug.LogError("IHShareFriendRow csak IHShareFriend elemekkel használható!");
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
        var friends = await tutorialSharePresenter.SearchFriends();
        var sharedUsers = tutorialSharePresenter.GetSharedUsers();
        var sharedUserIds = sharedUsers.Select(user => user.user._id).ToList();

        return friends.Select(friend => IHShareFriend.FromDto(friend, sharedUserIds.Contains(friend._id)) as IHViewElement).ToList();
    }

    public override void RowsLoaded(List<IHViewElement> elements) { }

    private void ShareWith()
    {
        tutorialSharePresenter.ShareWith(friend.userData._id);
    }
}