using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHFriendForInviteRow : IHListViewRow
{
    [SerializeField] private TextMeshProUGUI userNameText;
    [SerializeField] private IHAvatarWidget avatarWidget;
    [SerializeField] private Button inviteButton;
    [SerializeField] private Image buttonBackgroundImage;
    [SerializeField] private Image buttonIconImage;
    [SerializeField] private TextMeshProUGUI buttonText;
    [SerializeField] private Color disabledBackgroundColor;
    [SerializeField] private Color disabledContentColor;
    private IHFriendForInvite friend;
    private IHListView listView;
    private int searchVersion;

    public PartyPresenter partyPresenter =>
        AppInit.Instance.PartyPresenter;

    private void Awake()
    {
        inviteButton.onClick.AddListener(SendInvite);
    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHFriendForInvite friend)
        {
            BuildRow(friend);
        }
        else
        {
            Debug.LogError(
                "FriendsForInviteRow csak IHFriendForInvite elemekkel használható!"
            );
        }
    }

    private void BuildRow(IHFriendForInvite friend)
    {
        this.friend = friend;

        userNameText.text = friend.userData.name;
        avatarWidget.Initialize(friend.userData);

        inviteButton.interactable = !friend.inviteSent;

        if (friend.inviteSent)
        {
            buttonBackgroundImage.color = disabledBackgroundColor;
            buttonIconImage.color = disabledContentColor;
            buttonText.color = disabledContentColor;
        }
    }

    public override async Task<List<IHViewElement>> GetElements()
    {
        var friends = await partyPresenter.GetFriendsForInvite();

        return friends.ConvertAll(
            friend => IHFriendForInvite.CreateFromDto(friend) as IHViewElement
        );
    }

    private async void SendInvite()
    {
        if (friend == null || friend.inviteSent)
            return;

        try
        {
            await partyPresenter.SendPartyInvite(friend.userData._id);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    private async void RebuildView(EventArgs args)
    {
        var version = ++searchVersion;
        var currentListView = listView;

        if (currentListView == null)
            return;

        var elements = await currentListView.GetElements();

        if (this == null || currentListView == null || version != searchVersion)
            return;

        currentListView.BuildView(elements);
    }

    private void OnPartyInviteSent(PartyInviteSentEventArgs args)
    {
        if (args.inviteeId == friend?.userData._id)
        {
            friend.inviteSent = true;
            BuildRow(friend);
        }
    }

    public override void InitListeners()
    {
        base.InitListeners();

        partyPresenter.AddListenerOnPartyInviteSent(OnPartyInviteSent);
    }

    public override void DisposeListeners()
    {
        base.DisposeListeners();

        partyPresenter.RemoveListenerOnPartyInviteSent(OnPartyInviteSent);
    }

    public override void InitListenerRowListeners(IHListView listView)
    {
        base.InitListenerRowListeners(listView);

        this.listView = listView;

        partyPresenter.AddListenerOnSearchTextChanged(RebuildView);
        partyPresenter.AddListenerOnSearchTextCleared(RebuildView);
    }

    public override void DisposeListenerRowListeners()
    {
        base.DisposeListenerRowListeners();

        searchVersion++;
        listView = null;

        partyPresenter.RemoveListenerOnSearchTextChanged(RebuildView);
        partyPresenter.RemoveListenerOnSearchTextCleared(RebuildView);
    }

    private void OnDestroy()
    {
        inviteButton.onClick.RemoveListener(SendInvite);
    }
}