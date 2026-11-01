using System;

public class SetPlayerTypeUsecase
{
    private readonly IPartyService _service;
    public SetPlayerTypeUsecase(IPartyService service)
    {
        _service = service;
    }

    public void SetPlayerType(string playerId, CoopTaskPlayerType playerType)
    {
        _service.SetPlayerType(playerId, playerType);
    }
}