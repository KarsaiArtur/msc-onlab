using System;

public class SetPartyInviteSearchTextUsecase
{
    private readonly IPartyService _partyService;
    public event Action<EventArgs> OnSearchTextChanged;
    public event Action<EventArgs> OnSearchTextCleared;

    public SetPartyInviteSearchTextUsecase(IPartyService partyService)
    {
        _partyService = partyService;
    }

    public void SetSearchText(string searchText)
    {
        _partyService.SetSearchText(searchText);
        OnSearchTextChanged?.Invoke(EventArgs.Empty);
    }

    public void ClearSearchText()
    {
        _partyService.ClearSearchText();
        OnSearchTextCleared?.Invoke(EventArgs.Empty);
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