using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class FriendsPresenter : MonoBehaviour
{
    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    private SendFriendInviteUsecase _sendFriendInviteUsecase;
    private GetFriendsUsecase _getFriendsUsecase;
    private GetFriendRequestsUsecase _getFriendRequestsUsecase;
    private RemoveFriendUsecase _removeFriendUsecase;
    private AcceptFriendInviteUsecase _acceptFriendInviteUsecase;
    private RejectFriendInviteUsecase _rejectFriendInviteUsecase;
    public void SetUsecases(
        SendFriendInviteUsecase sendFriendInviteUsecase,
        GetFriendsUsecase getFriendsUsecase,
        GetFriendRequestsUsecase getFriendRequestsUsecase,
        RemoveFriendUsecase removeFriendUsecase,
        AcceptFriendInviteUsecase acceptFriendInviteUsecase,
        RejectFriendInviteUsecase rejectFriendUsecase
    )
    {
        _sendFriendInviteUsecase = sendFriendInviteUsecase;
        _getFriendsUsecase = getFriendsUsecase;
        _getFriendRequestsUsecase = getFriendRequestsUsecase;
        _removeFriendUsecase = removeFriendUsecase;
        _acceptFriendInviteUsecase = acceptFriendInviteUsecase;
        _rejectFriendInviteUsecase = rejectFriendUsecase;
    }

    public async Task SendFriendInvite(string friendName)
    {
        await _sendFriendInviteUsecase.SendFriendInvite(friendName);
    }

    public async Task RemoveFriend(string playerId)
    {
        await _removeFriendUsecase.RemoveFriend(playerId);
    }

    public async Task AcceptFriendInvite(string playerId)
    {
        await _acceptFriendInviteUsecase.AcceptFriendInvite(playerId);
    }

    public async Task RejectFriendInvite(string playerId)
    {
        await _rejectFriendInviteUsecase.RejectFriendInvite(playerId);
    }

    public async Task<List<FriendDto>> GetFriends()
    {
        return await _getFriendsUsecase.GetFriends();
    }

    public async Task<List<FriendRequestDto>> GetFriendRequests()
    {
        return await _getFriendRequestsUsecase.GetFriendRequests();
    }


    //Add Listeners
    public void AddListenerOnFriendInviteSent(Action<FriendInviteSentEventArgs> listener)
    {
        _sendFriendInviteUsecase.OnChange(listener);
    }

    public void AddListenerOnFriendRemoved(Action<EventArgs> listener)
    {
        _removeFriendUsecase.OnChange(listener);
    }

    public void AddListenerOnFriendInviteAccepted(Action<EventArgs> listener)
    {
        _acceptFriendInviteUsecase.OnChange(listener);
    }

    public void AddListenerOnFriendInviteRejected(Action<EventArgs> listener)
    {
        _rejectFriendInviteUsecase.OnChange(listener);
    }

    //Remove Listeners
    public void RemoveListenerOnFriendRemoved(Action<EventArgs> listener)
    {
        _removeFriendUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnFriendInviteSent(Action<FriendInviteSentEventArgs> listener)
    {
        _sendFriendInviteUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnFriendInviteAccepted(Action<EventArgs> listener)
    {
        _acceptFriendInviteUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnFriendInviteRejected(Action<EventArgs> listener)
    {
        _rejectFriendInviteUsecase.RemoveListener(listener);
    }
}