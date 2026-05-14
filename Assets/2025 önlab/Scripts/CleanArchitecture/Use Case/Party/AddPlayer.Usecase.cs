using System;

public class AddPlayerUsecase
{
    public event Action<EventArgs> OnPartyMemberAdded;
    private readonly IPartyService _service;
    private readonly IPlayerService _playerService;
    public AddPlayerUsecase(IPartyService service, IPlayerService playerService)
    {
        _service = service;
        _playerService = playerService;
    }

    public void AddCurrentPlayer()
    {
        var currentPlayer = _playerService.GetCurrentPlayer();
        var partyMember = PartyMemberDto.CreateFromPlayerDto(currentPlayer, PartyRole.Student);
        _service.AddPlayer(partyMember);
        OnPartyMemberAdded?.Invoke(new EventArgs());
    }

    public void AddPlayer(PartyMemberDto playerData)
    {
        _service.AddPlayer(playerData);
        OnPartyMemberAdded?.Invoke(new EventArgs());
    }
    
    public void OnChange(Action<EventArgs> listener)
    {
        OnPartyMemberAdded += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnPartyMemberAdded -= listener;
    }
}