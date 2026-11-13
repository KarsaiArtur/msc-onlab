using System;
using System.Threading.Tasks;

public class AcceptPartyInviteUsecase
{
    private readonly IPartyService _partyService;

    public event Action<PartyInviteAcceptedEventArgs> OnPartyInviteAccepted;

    public AcceptPartyInviteUsecase(IPartyService partyService)
    {
        _partyService = partyService;
    }

    public async Task AcceptPartyInvite(string partyInviteId)
    {
        await _partyService.AcceptPartyInvite(partyInviteId);

        OnPartyInviteAccepted?.Invoke(new PartyInviteAcceptedEventArgs(partyInviteId));
    }

    public void OnChange(Action<PartyInviteAcceptedEventArgs> listener)
    {
        OnPartyInviteAccepted += listener;
    }

    public void RemoveListener(Action<PartyInviteAcceptedEventArgs> listener)
    {
        OnPartyInviteAccepted -= listener;
    }
}