using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHIncomingFriendInviteRow : IHListViewRow
{
    [SerializeField] TextMeshProUGUI userNameText;
    [SerializeField] Button acceptButton;
    [SerializeField] Button rejectButton;
    [SerializeField] IHAvatarWidget avatarWidget;

    IHFriendRelation invite;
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
        acceptButton.onClick.AddListener(AcceptInvite);
        rejectButton.onClick.AddListener(RejectInvite);
    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHFriendRelation invite)
        {
            BuildRow(invite);
        }
        else
        {
            Debug.LogError("IHIncomingFriendInviteRow csak IHFriendRelation elemekkel használható!");
        }
    }

    private void BuildRow(IHFriendRelation invite)
    {
        this.invite = invite;
        userNameText.text = invite.user.name;
        avatarWidget.Initialize(invite.user);
    }

    public override async Task<List<IHViewElement>> GetElements()
    {
        var invites = await friendsPresenter.GetPendingReceivedInvites();
        return invites.ConvertAll(invite => IHFriendRelation.FromDto(invite) as IHViewElement);
    }

    private void AcceptInvite()
    {
        if (invite == null) return;

        friendsPresenter.AcceptFriendInvite(invite.friendInviteId);
    }

    private void RejectInvite()
    {
        if (invite == null) return;

        friendsPresenter.RejectFriendInvite(invite.friendInviteId);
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

    private void OnFriendInviteAccepted(FriendInviteAcceptedEventArgs args)
    {
        RebuildView(args);
    }

    private void OnFriendInviteRejected(FriendInviteRejectedEventArgs args)
    {
        RebuildView(args);
    }

    public override void InitListenerRowListeners(IHListView listView)
    {
        base.InitListenerRowListeners(listView);
        this.listView = listView;

        friendsPresenter.AddListenerOnSearchTextChanged(RebuildView);
        friendsPresenter.AddListenerOnFriendInviteAccepted(OnFriendInviteAccepted);
        friendsPresenter.AddListenerOnFriendInviteRejected(OnFriendInviteRejected);
    }

    public override void DisposeListenerRowListeners()
    {
        base.DisposeListenerRowListeners();

        searchVersion++;
        listView = null;

        friendsPresenter.RemoveListenerOnSearchTextChanged(RebuildView);
        friendsPresenter.RemoveListenerOnFriendInviteAccepted(OnFriendInviteAccepted);
        friendsPresenter.RemoveListenerOnFriendInviteRejected(OnFriendInviteRejected);
    }

    void OnDestroy()
    {
        acceptButton.onClick.RemoveListener(AcceptInvite);
        rejectButton.onClick.RemoveListener(RejectInvite);
    }
}