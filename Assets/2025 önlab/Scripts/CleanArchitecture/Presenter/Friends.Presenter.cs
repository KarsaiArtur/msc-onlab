using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class FriendsPresenter : MonoBehaviour
{
    private GetFriendRelationsUsecase _getFriendRelationsUsecase;
    private SearchUsersUsecase _searchUsersUsecase;
    private SetSearchTextUsecase _setFriendSearchTextUsecase;
    private SendFriendInviteUsecase _sendFriendInviteUsecase;
    private AcceptFriendInviteUsecase _acceptFriendInviteUsecase;
    private RejectFriendInviteUsecase _rejectFriendInviteUsecase;
    private RemoveFriendInviteUsecase _removeFriendInviteUsecase;
    private CancelFriendInviteUsecase _cancelFriendInviteUsecase;
    private LoadFriendInviteCountsUsecase _loadFriendInviteCountsUsecase;

    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void SetUsecases(
        GetFriendRelationsUsecase getFriendRelationsUsecase,
        SearchUsersUsecase searchUsersUsecase,
        SetSearchTextUsecase setFriendSearchTextUsecase,
        SendFriendInviteUsecase sendFriendInviteUsecase,
        AcceptFriendInviteUsecase acceptFriendInviteUsecase,
        RejectFriendInviteUsecase rejectFriendInviteUsecase,
        RemoveFriendInviteUsecase removeFriendInviteUsecase,
        CancelFriendInviteUsecase cancelFriendInviteUsecase,
        LoadFriendInviteCountsUsecase loadFriendInviteCountsUsecase
    )
    {
        _getFriendRelationsUsecase = getFriendRelationsUsecase;
        _searchUsersUsecase = searchUsersUsecase;
        _setFriendSearchTextUsecase = setFriendSearchTextUsecase;
        _sendFriendInviteUsecase = sendFriendInviteUsecase;
        _acceptFriendInviteUsecase = acceptFriendInviteUsecase;
        _rejectFriendInviteUsecase = rejectFriendInviteUsecase;
        _removeFriendInviteUsecase = removeFriendInviteUsecase;
        _cancelFriendInviteUsecase = cancelFriendInviteUsecase;
        _loadFriendInviteCountsUsecase = loadFriendInviteCountsUsecase;
    }

    // Actions
    public async Task<List<FriendRelationDto>> GetFriends()
    {
        var result = await _getFriendRelationsUsecase.GetFriends();
        await RefreshCounts();
        return result;
    }

    public async Task<List<FriendRelationDto>> GetPendingSentInvites()
    {
        var result = await _getFriendRelationsUsecase.GetPendingSentInvites();
        await RefreshCounts();
        return result;
    }

    public async Task<List<FriendRelationDto>> GetPendingReceivedInvites()
    {
        var result = await _getFriendRelationsUsecase.GetPendingReceivedInvites();
        await RefreshCounts();
        return result;
    }

    public async Task<List<FriendSearchUserDto>> SearchUsers()
    {
        var result = await _searchUsersUsecase.SearchUsers();
        await RefreshCounts();
        return result;
    }

    public void SetSearchText(string searchText)
    {
        _setFriendSearchTextUsecase.SetSearchText(searchText);
    }

    public void ClearSearchText()
    {
        _setFriendSearchTextUsecase.ClearSearchText();
    }

    public async Task SendFriendInvite(string userId)
    {
        await _sendFriendInviteUsecase.SendFriendInvite(userId);
    }

    public async Task AcceptFriendInvite(string friendInviteId)
    {
        await _acceptFriendInviteUsecase.AcceptFriendInvite(friendInviteId);
    }

    public async Task RejectFriendInvite(string friendInviteId)
    {
        await _rejectFriendInviteUsecase.RejectFriendInvite(friendInviteId);
    }

    public async Task RemoveFriendInvite(string friendInviteId)
    {
        await _removeFriendInviteUsecase.RemoveFriendInvite(friendInviteId);
    }

    public async Task CancelFriendInvite(string friendInviteId)
    {
        await _cancelFriendInviteUsecase.CancelFriendInvite(friendInviteId);
    }

    public Task RefreshCounts()
    {
        return _loadFriendInviteCountsUsecase.Load();
    }

    public int GetCount(FriendTabCountType countType)
    {
        return _loadFriendInviteCountsUsecase.GetCount(countType);
    }

    // Add Listeners

    public void AddListenerOnFriendInviteSent(Action<FriendInviteSentEventArgs> listener)
    {
        _sendFriendInviteUsecase.OnChange(listener);
    }

    public void AddListenerOnFriendInviteAccepted(Action<FriendInviteAcceptedEventArgs> listener)
    {
        _acceptFriendInviteUsecase.OnChange(listener);
    }

    public void AddListenerOnFriendInviteRejected(Action<FriendInviteRejectedEventArgs> listener)
    {
        _rejectFriendInviteUsecase.OnChange(listener);
    }

    public void AddListenerOnFriendInviteRemoved(Action<FriendInviteRemovedEventArgs> listener)
    {
        _removeFriendInviteUsecase.OnChange(listener);
    }

    public void AddListenerOnFriendInviteCancelled(Action<FriendInviteCancelledEventArgs> listener)
    {
        _cancelFriendInviteUsecase.OnChange(listener);
    }

    public void AddListenerOnSearchTextChanged(Action<EventArgs> listener)
    {
        _setFriendSearchTextUsecase.OnChange(listener);
    }

    public void AddListenerOnCountsChanged(Action<EventArgs> listener)
    {
        _loadFriendInviteCountsUsecase.OnChange(listener);
    }
    
    public void AddListenerOnSearchTextCleared(Action<EventArgs> listener)
    {
        _setFriendSearchTextUsecase.OnClear(listener);
    }

    // Remove Listeners

    public void RemoveListenerOnFriendInviteSent(Action<FriendInviteSentEventArgs> listener)
    {
        _sendFriendInviteUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnFriendInviteAccepted(Action<FriendInviteAcceptedEventArgs> listener)
    {
        _acceptFriendInviteUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnFriendInviteRejected(Action<FriendInviteRejectedEventArgs> listener)
    {
        _rejectFriendInviteUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnFriendInviteRemoved(Action<FriendInviteRemovedEventArgs> listener)
    {
        _removeFriendInviteUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnFriendInviteCancelled(Action<FriendInviteCancelledEventArgs> listener)
    {
        _cancelFriendInviteUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnSearchTextChanged(Action<EventArgs> listener)
    {
        _setFriendSearchTextUsecase.RemoveListener(listener);
    }
    
    public void RemoveListenerOnCountsChanged(Action<EventArgs> listener)
    {
        _loadFriendInviteCountsUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnSearchTextCleared(Action<EventArgs> listener)
    {
        _setFriendSearchTextUsecase.RemoveClearListener(listener);
    }
}