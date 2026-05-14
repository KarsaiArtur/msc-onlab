using System;
using System.Threading.Tasks;

public class IsAuthenticatedUsecase
{
    private readonly IPlayerService _service;
    public IsAuthenticatedUsecase(IPlayerService service)
    {
        _service = service;
    }

    public bool IsAuthenticated()
    {
        return _service.IsAuthenticated();
    }
}