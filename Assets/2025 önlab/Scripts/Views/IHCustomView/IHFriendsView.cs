using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mirror;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class IHFriendsView : InfoHubView
{
    [SerializeField] TMP_InputField friendInviteInputField;
    [SerializeField] Button addFriendButton;
    [SerializeField] IHListView friendListView;
    [SerializeField] IHListView friendRequestsListView;
    [SerializeField] TextMeshProUGUI addFriendResultText;


    public FriendsPresenter friendsPresenter 
    {
        get
        {
            return AppInit.Instance.FriendsPresenter;
        }
    }

    void Awake()
    {
        addFriendButton.onClick.AddListener(async() =>
        {
            await SendFriendInvite();
        });
    }

    public override async void ReBuildView(List<IHViewElement> elementList)
    {
        BuildView(elementList);
    }

    public override void BuildView(List<IHViewElement> elements)
    {
        BuildView();
    }

    private async void BuildView()
    {
        if (friendListView == null) return;
        var friendElements = await friendListView.GetElements();
        friendListView.BuildView(friendElements);

        var friendRequestsElements = await friendRequestsListView.GetElements();
        friendRequestsListView.BuildView(friendRequestsElements);
    }

    private async Task SendFriendInvite()
    {
        await friendsPresenter.SendFriendInvite(friendInviteInputField.text);
    }

    public override void InitListeners(InfoHub infoHub)
    {
        friendsPresenter.AddListenerOnFriendInviteSent(OnFriendAdded);
    }

    public override void DisposeListeners()
    {
        friendsPresenter.RemoveListenerOnFriendInviteSent(OnFriendAdded);
    }

    private void OnFriendAdded(FriendInviteSentEventArgs args)
    {
        ReBuildView(new List<IHViewElement>());
    }
}
