using System;
using UnityEngine;

public class SetSearchTextUsecase
{
    public event Action<EventArgs> OnSearchTextChanged;
    public event Action<EventArgs> OnSearchTextCleared;
    private readonly IFriendsService _friendsService;

    public SetSearchTextUsecase(IFriendsService friendsService)
    {
        _friendsService = friendsService;
    }

    public void SetSearchText(string searchText)
    {
        _friendsService.SetSearchText(searchText);
        OnSearchTextChanged?.Invoke(new EventArgs());
    }

    public void ClearSearchText()
    {
        _friendsService.ClearSearchText();
        OnSearchTextCleared?.Invoke(new EventArgs());
        OnSearchTextChanged?.Invoke(new EventArgs());
    }

    public void OnChange(Action<EventArgs> listener)
    {
        OnSearchTextChanged += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnSearchTextChanged -= listener;
    }

    public void OnClear(Action<EventArgs> listener)
    {
        OnSearchTextCleared += listener;
    }

    public void RemoveClearListener(Action<EventArgs> listener)
    {
        OnSearchTextCleared -= listener;
    }
}