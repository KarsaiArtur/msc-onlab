using System.Threading.Tasks;

public class GetUserTutorialsStatisticsUsecase
{
    private readonly IProfileService _profileService;

    public GetUserTutorialsStatisticsUsecase(IProfileService profileService)
    {
        _profileService = profileService;
    }

    public async Task<UserStatisticsDto> GetUserTutorialsStatistics()
    {
        return await _profileService.GetUserTutorialsStatistics();
    }
}