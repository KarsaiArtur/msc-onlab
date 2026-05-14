using System;

public class RemovePlayerUsecase
{
    public event Action<EventArgs> OnPartyMemberRemoved;
    private readonly IPartyService _service;
    public RemovePlayerUsecase(IPartyService service)
    {
        _service = service;
    }

    public void RemovePlayer(string playerId)
    {
        _service.RemovePlayer(playerId);
        OnPartyMemberRemoved?.Invoke(EventArgs.Empty);
    }

    public void LeaveParty()
    {
        var currentPlayer = AppInit.Instance.PlayerPresenter.GetCurrentPlayer();
        _service.RemovePlayer(currentPlayer.id);
        OnPartyMemberRemoved?.Invoke(EventArgs.Empty);
    }

    public void DisbandParty()
    {
        _service.DisbandParty();
        OnPartyMemberRemoved?.Invoke(EventArgs.Empty);
    }

    public void OnChange(Action<EventArgs> listener)
    {
        OnPartyMemberRemoved += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnPartyMemberRemoved -= listener;
    }
}