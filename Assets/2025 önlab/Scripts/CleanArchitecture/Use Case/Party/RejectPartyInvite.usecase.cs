using System;
using System.Threading.Tasks;

public class RejectPartyInviteUsecase
{
    private readonly IPartyService _partyService;

    public event Action<PartyInviteRejectedEventArgs> OnPartyInviteRejected;

    public RejectPartyInviteUsecase(IPartyService partyService)
    {
        _partyService = partyService;
    }

    public async Task RejectPartyInvite(string partyInviteId)
    {
        await _partyService.RejectPartyInvite(partyInviteId);

        OnPartyInviteRejected?.Invoke(new PartyInviteRejectedEventArgs(partyInviteId));
    }

    public void OnChange(Action<PartyInviteRejectedEventArgs> listener)
    {
        OnPartyInviteRejected += listener;
    }

    public void RemoveListener(Action<PartyInviteRejectedEventArgs> listener)
    {
        OnPartyInviteRejected -= listener;
    }
}