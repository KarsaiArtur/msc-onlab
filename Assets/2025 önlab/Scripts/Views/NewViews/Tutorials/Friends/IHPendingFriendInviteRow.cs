using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHPendingFriendInviteRow : IHListViewRow
{
    [SerializeField] TextMeshProUGUI userNameText;
    [SerializeField] Button cancelButton;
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
        cancelButton.onClick.AddListener(CancelInvite);
    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHFriendRelation invite)
        {
            BuildRow(invite);
        }
        else
        {
            Debug.LogError("IHPendingFriendInviteRow csak IHFriendRelation elemekkel használható!");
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
        var invites = await friendsPresenter.GetPendingSentInvites();
        return invites.ConvertAll(invite => IHFriendRelation.FromDto(invite) as IHViewElement);
    }

    private void CancelInvite()
    {
        if (invite == null) return;

        friendsPresenter.CancelFriendInvite(invite.friendInviteId);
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

    private void OnFriendInviteCancelled(FriendInviteCancelledEventArgs args)
    {
        RebuildView(args);
    }

    public override void InitListenerRowListeners(IHListView listView)
    {
        base.InitListenerRowListeners(listView);
        this.listView = listView;

        friendsPresenter.AddListenerOnSearchTextChanged(RebuildView);
        friendsPresenter.AddListenerOnFriendInviteCancelled(OnFriendInviteCancelled);
    }

    public override void DisposeListenerRowListeners()
    {
        base.DisposeListenerRowListeners();

        searchVersion++;
        listView = null;

        friendsPresenter.RemoveListenerOnSearchTextChanged(RebuildView);
        friendsPresenter.RemoveListenerOnFriendInviteCancelled(OnFriendInviteCancelled);
    }

    void OnDestroy()
    {
        cancelButton.onClick.RemoveListener(CancelInvite);
    }
}