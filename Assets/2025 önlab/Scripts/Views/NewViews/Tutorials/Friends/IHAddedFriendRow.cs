using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHAddedFriendRow : IHListViewRow
{
    [SerializeField] TextMeshProUGUI userNameText;
    [SerializeField] Button removeButton;
    [SerializeField] IHAvatarWidget avatarWidget;

    IHFriendRelation friend;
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
        removeButton.onClick.AddListener(RemoveFriend);
    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHFriendRelation friend)
        {
            BuildRow(friend);
        }
        else
        {
            Debug.LogError("IHAddedFriendRow csak IHFriendRelation elemekkel használható!");
        }
    }

    private void BuildRow(IHFriendRelation friend)
    {
        this.friend = friend;
        userNameText.text = friend.user.name;
        avatarWidget.Initialize(friend.user);
    }

    public override async Task<List<IHViewElement>> GetElements()
    {
        var friends = await friendsPresenter.GetFriends();
        return friends.ConvertAll(friend => IHFriendRelation.FromDto(friend) as IHViewElement);
    }

    private void RemoveFriend()
    {
        friendsPresenter.RemoveFriendInvite(friend.friendInviteId);
    }


    private async void RebuildList(EventArgs args)
    {
        var version = ++searchVersion;
        var currentListView = listView;

        if (currentListView == null) return;

        var elements = await currentListView.GetElements();

        if (this == null || currentListView == null || version != searchVersion) return;

        currentListView.BuildView(elements);
    }

    private void OnFriendInviteRemoved(FriendInviteRemovedEventArgs args)
    {
        RebuildList(args);
    }

    public override void InitListenerRowListeners(IHListView listView)
    {
        base.InitListenerRowListeners(listView);
        this.listView = listView;
        Debug.Log("IHAddedFriendRow: InitListenerRowListeners called, listView set.");

        friendsPresenter.AddListenerOnSearchTextChanged(RebuildList);
        friendsPresenter.AddListenerOnFriendInviteRemoved(OnFriendInviteRemoved);
    }

    public override void DisposeListenerRowListeners()
    {
        base.DisposeListenerRowListeners();

        searchVersion++;
        listView = null;

        friendsPresenter.RemoveListenerOnSearchTextChanged(RebuildList);
        friendsPresenter.RemoveListenerOnFriendInviteRemoved(OnFriendInviteRemoved);
    }

    void OnDestroy()
    {
        removeButton.onClick.RemoveListener(RemoveFriend);
    }
}