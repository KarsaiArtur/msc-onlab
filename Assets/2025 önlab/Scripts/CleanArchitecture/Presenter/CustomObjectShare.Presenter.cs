using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class CustomObjectSharePresenter : MonoBehaviour
{
    private ShareCustomObjectUsecase _shareCustomObjectUsecase;
    private ToggleCustomObjectAccessLevelUsecase _toggleAccessLevelUsecase;
    private ListSharedUsersForCustomObjectUsecase _listSharedUsersUsecase;
    private RemoveCustomObjectShareUsecase _removeShareUsecase;
    private SearchFriendsUsecase _searchFriendsUsecase;

    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void SetUsecases(
        ShareCustomObjectUsecase shareCustomObjectUsecase,
        ToggleCustomObjectAccessLevelUsecase toggleAccessLevelUsecase,
        ListSharedUsersForCustomObjectUsecase listSharedUsersUsecase,
        RemoveCustomObjectShareUsecase removeShareUsecase,
        SearchFriendsUsecase searchFriendsUsecase
    )
    {
        _shareCustomObjectUsecase = shareCustomObjectUsecase;
        _toggleAccessLevelUsecase = toggleAccessLevelUsecase;
        _listSharedUsersUsecase = listSharedUsersUsecase;
        _removeShareUsecase = removeShareUsecase;
        _searchFriendsUsecase = searchFriendsUsecase;
    }

    public Task ShareWith(string userId)
    {
        return _shareCustomObjectUsecase.ShareWith(userId);
    }

    public Task ToggleAccessLevel(string userId)
    {
        return _toggleAccessLevelUsecase.ToggleAccessLevel(userId);
    }

    public Task<List<CustomObjectSharedUserDto>> LoadSharedUsers(string customObjectId)
    {
        return _listSharedUsersUsecase.Load(customObjectId);
    }

    public List<CustomObjectSharedUserDto> GetSharedUsers()
    {
        return _listSharedUsersUsecase.GetSharedUsers();
    }

    public Task RemoveShare(string userId)
    {
        return _removeShareUsecase.RemoveShare(userId);
    }

    public void SetFriendSearchText(string searchText)
    {
        _searchFriendsUsecase.SetSearchText(searchText);
    }

    public Task<List<CachedUserData>> SearchFriends()
    {
        return _searchFriendsUsecase.SearchFriends();
    }

    // Add Listeners
    public void AddListenerOnCustomObjectShared(
        Action<CustomObjectSharedEventArgs> listener)
    {
        _shareCustomObjectUsecase.OnChange(listener);
    }

    public void AddListenerOnAccessLevelChanged(
        Action<CustomObjectAccessLevelChangedEventArgs> listener)
    {
        _toggleAccessLevelUsecase.OnChange(listener);
    }

    public void AddListenerOnShareRemoved(
        Action<CustomObjectShareRemovedEventArgs> listener)
    {
        _removeShareUsecase.OnChange(listener);
    }

    // Remove Listeners
    public void RemoveListenerOnCustomObjectShared(
        Action<CustomObjectSharedEventArgs> listener)
    {
        _shareCustomObjectUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnAccessLevelChanged(
        Action<CustomObjectAccessLevelChangedEventArgs> listener)
    {
        _toggleAccessLevelUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnShareRemoved(
        Action<CustomObjectShareRemovedEventArgs> listener)
    {
        _removeShareUsecase.RemoveListener(listener);
    }
}