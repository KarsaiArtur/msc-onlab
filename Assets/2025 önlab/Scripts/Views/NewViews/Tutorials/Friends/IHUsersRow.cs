using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHUserRow : IHListViewRow
{
    [SerializeField] TextMeshProUGUI userNameText;
    [SerializeField] Button addButton;
    [SerializeField] Color disabledBackgroundColor;
    [SerializeField] Color disabledContentColor;
    [SerializeField] Image buttonBackgroundImage;
    [SerializeField] Image buttonIconImage;
    [SerializeField] TextMeshProUGUI buttonText;
    [SerializeField] IHAvatarWidget avatarWidget;

    IHUser user;
    IHListView listView;
    int searchVersion;

    public FriendsPresenter friendsPresenter
    {
        get
        {
            return AppInit.Instance.FriendsPresenter;
        }
    }

    void Awake()
    {
        addButton.onClick.AddListener(AddFriend);
    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHUser user)
        {
            BuildRow(user);
        }
        else
        {
            Debug.LogError("IHUsersRow csak IHUser elemekkel használható!");
        }
    }

    private void BuildRow(IHUser user)
    {
        this.user = user;
        userNameText.text = user.userData.name;
        avatarWidget.Initialize(user.userData);
        
        addButton.interactable = !user.hasExistingRelation;
        if (user.hasExistingRelation)
        {
            buttonBackgroundImage.color = disabledBackgroundColor;
            buttonIconImage.color = disabledContentColor;
            buttonText.color = disabledContentColor;
        }
    }

    public override async Task<List<IHViewElement>> GetElements()
    {
        var users = await friendsPresenter.SearchUsers();
        return users.ConvertAll(user => IHUser.FromDto(user) as IHViewElement);
    }

    private void AddFriend()
    {
        if (user == null) return;

        friendsPresenter.SendFriendInvite(user.userData._id);
    }

    private async void RebuildView(EventArgs args)
    {
        var version = ++searchVersion;
        var currentListView = listView;

        if (currentListView == null) return;

        var elements = await currentListView.GetElements();

        if (this == null || currentListView == null || version != searchVersion) return;

        currentListView.BuildView(elements);
    }

    private void OnFriendInviteSent(FriendInviteSentEventArgs args)
    {
        RebuildView(args);
    }

    public override void InitListenerRowListeners(IHListView listView)
    {
        base.InitListenerRowListeners(listView);
        this.listView = listView;

        friendsPresenter.AddListenerOnSearchTextChanged(RebuildView);
        friendsPresenter.AddListenerOnFriendInviteSent(OnFriendInviteSent);
    }

    public override void DisposeListenerRowListeners()
    {
        base.DisposeListenerRowListeners();

        searchVersion++;
        listView = null;

        friendsPresenter.RemoveListenerOnSearchTextChanged(RebuildView);
        friendsPresenter.RemoveListenerOnFriendInviteSent(OnFriendInviteSent);
    }

    void OnDestroy()
    {
        addButton.onClick.RemoveListener(AddFriend);
    }
}