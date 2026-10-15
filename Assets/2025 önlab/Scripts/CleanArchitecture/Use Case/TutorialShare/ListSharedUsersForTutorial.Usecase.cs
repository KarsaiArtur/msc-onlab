using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class ListSharedUsersForTutorialUsecase
{

    private readonly ITutorialShareService _service;

    public ListSharedUsersForTutorialUsecase(ITutorialShareService service)
    {
        _service = service;
    }

    public async Task<List<TutorialSharedUserDto>> Load(string tutorialId)
    {
        return await _service.ListSharedUsersForTutorial(tutorialId);
    }

    public List<TutorialSharedUserDto> GetSharedUsers()
    {
        return _service.GetSharedUsers();
    }
}