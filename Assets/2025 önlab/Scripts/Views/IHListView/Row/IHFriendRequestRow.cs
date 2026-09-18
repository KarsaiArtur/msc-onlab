using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mirror;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHFriendRequestRow : IHListViewRow
{
    [SerializeField] TextMeshProUGUI requesterName;
    [SerializeField] Button acceptFriendButton;
    [SerializeField] Button rejectFriendButton;
    public FriendsPresenter FriendsPresenter
    {
        get
        {
            return AppInit.Instance.FriendsPresenter;
        }
    }
    private string requestId;
    void Awake()
    {
        acceptFriendButton.onClick.AddListener(async () =>
        {
            await AcceptFriendInvite();
        });
        rejectFriendButton.onClick.AddListener(async () =>
        {
            await RejectFriendInvite();
        });
    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHFriendRequest friendRequest)
        {
            requestId = friendRequest.requestId;
            BuildRow(friendRequest);
        }
        else
        {
            Debug.LogError("IHTestRow csak IHTutorialObject elemekkel használható!");
        }
    }

    private async Task AcceptFriendInvite()
    {
        await FriendsPresenter.AcceptFriendInvite(requestId);
    }

    private async Task RejectFriendInvite()
    {
        await FriendsPresenter.RejectFriendInvite(requestId);
    }

    public async override Task<List<IHViewElement>> GetElements()
    {
        return (await FriendsPresenter.GetFriendRequests()).ConvertAll(obj => IHFriendRequest.CreateFromFriendRequestDto(obj) as IHViewElement);
    }

    private void BuildRow(IHFriendRequest friendRequest)
    {
        requesterName.text = friendRequest.userName;
    }
}
