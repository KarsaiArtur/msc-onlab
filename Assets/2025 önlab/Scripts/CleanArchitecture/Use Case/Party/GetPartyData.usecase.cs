using System.Collections.Generic;

public class GetPartyDataUsecase
{
    private readonly IPartyService _service;
    private readonly IPlayerService _playerService;
    public GetPartyDataUsecase(IPartyService service)
    {
        _service = service;
    }

    public List<PlayerDto> GetPartyMembers()
    {
        return _service.GetPartyMembers();
    }

    public bool IsPartyActive()
    {
        return _service.IsPartyActive();
    }

    public bool IsPartyLeader()
    {
        var currentPlayer = _playerService.GetCurrentPlayer();
        return _service.IsPartyLeader(currentPlayer.id);
    }
}