using System;
using System.Threading.Tasks;

public class SendPartyInviteUsecase
{
    private readonly IPartyService _partyService;

    public event Action<PartyInviteSentEventArgs> OnPartyInviteSent;

    public SendPartyInviteUsecase(IPartyService partyService)
    {
        _partyService = partyService;
    }

    public async Task SendPartyInvite(string inviteeId, string partyCode, string tutorialId)
    {
        await _partyService.SendPartyInvite(
            inviteeId,
            partyCode,
            tutorialId
        );

        OnPartyInviteSent?.Invoke(new PartyInviteSentEventArgs(inviteeId));
    }

    public void OnChange(Action<PartyInviteSentEventArgs> listener)
    {
        OnPartyInviteSent += listener;
    }

    public void RemoveListener(Action<PartyInviteSentEventArgs> listener)
    {
        OnPartyInviteSent -= listener;
    }
}