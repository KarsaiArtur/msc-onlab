using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class TutorialSharePresenter : MonoBehaviour
{
    private ShareTutorialUsecase _shareTutorialUsecase;
    private ToggleTutorialAccessLevelUsecase _toggleAccessLevelUsecase;
    private ListSharedUsersForTutorialUsecase _listSharedUsersUsecase;
    private RemoveTutorialShareUsecase _removeShareUsecase;
    private SearchFriendsUsecase _searchFriendsUsecase;

    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void SetUsecases(
        ShareTutorialUsecase shareTutorialUsecase,
        ToggleTutorialAccessLevelUsecase toggleAccessLevelUsecase,
        ListSharedUsersForTutorialUsecase listSharedUsersUsecase,
        RemoveTutorialShareUsecase removeShareUsecase,
        SearchFriendsUsecase searchFriendsUsecase
    )
    {
        _shareTutorialUsecase = shareTutorialUsecase;
        _toggleAccessLevelUsecase = toggleAccessLevelUsecase;
        _listSharedUsersUsecase = listSharedUsersUsecase;
        _removeShareUsecase = removeShareUsecase;
        _searchFriendsUsecase = searchFriendsUsecase;
    }

    // Actions

    public Task ShareWith(string userId)
    {
        return _shareTutorialUsecase.ShareWith(userId);
    }

    public async Task ToggleAccessLevel(string userId)
    {
        await _toggleAccessLevelUsecase.ToggleAccessLevel(userId);
    }

    public Task<List<TutorialSharedUserDto>> LoadSharedUsers(string tutorialId)
    {
        return _listSharedUsersUsecase.Load(tutorialId);
    }

    public List<TutorialSharedUserDto> GetSharedUsers()
    {
        return _listSharedUsersUsecase.GetSharedUsers();
    }

    public async Task RemoveShare(string userId)
    {
        await _removeShareUsecase.RemoveShare(userId);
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

    public void AddListenerOnTutorialShared(Action<TutorialSharedEventArgs> listener)
    {
        _shareTutorialUsecase.OnChange(listener);
    }

    public void AddListenerOnAccessLevelChanged(Action<TutorialAccessLevelChangedEventArgs> listener)
    {
        _toggleAccessLevelUsecase.OnChange(listener);
    }

    public void AddListenerOnShareRemoved(Action<TutorialShareRemovedEventArgs> listener)
    {
        _removeShareUsecase.OnChange(listener);
    }

    // Remove Listeners

    public void RemoveListenerOnTutorialShared(Action<TutorialSharedEventArgs> listener)
    {
        _shareTutorialUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnAccessLevelChanged(Action<TutorialAccessLevelChangedEventArgs> listener)
    {
        _toggleAccessLevelUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnShareRemoved(Action<TutorialShareRemovedEventArgs> listener)
    {
        _removeShareUsecase.RemoveListener(listener);
    }
}