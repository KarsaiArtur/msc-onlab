using System;
using UnityEngine;

public class LogoutUsecase
{
    public event Action<EventArgs> OnUserLoggedout;
    private readonly IPlayerService _service;
    private readonly IPartyService _partyService;

    public LogoutUsecase(IPlayerService service, IPartyService partyService)
    {
        _service = service;
        _partyService = partyService;
    }

    public void Logout()
    {
        _service.Logout();

        PartyLeaveManager.Leave();
        OnUserLoggedout?.Invoke(new EventArgs());
    }
    
    public void OnChange(Action<EventArgs> listener)
    {
        OnUserLoggedout += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnUserLoggedout -= listener;
    }
}