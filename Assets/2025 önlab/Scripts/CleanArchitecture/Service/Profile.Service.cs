using System.Threading.Tasks;
using UnityEngine;

public class ProfileService : IProfileService
{
    private readonly IHttpClientService _httpService;
    private PlayerDto _player;
    private AvatarColorTarget _selectedColorTarget = AvatarColorTarget.PRIMARY;

    public ProfileService(IHttpClientService httpService)
    {
        _httpService = httpService;
    }

    public void SetPlayer(PlayerDto player)
    {
        if (player == null)
        {
            _player = null;
            return;
        }

        _player = new PlayerDto
        {
            _id = player._id,
            name = player.name,
            primaryColor = player.primaryColor,
            secondaryColor = player.secondaryColor,
            avatarIcon = player.avatarIcon
        };

        _selectedColorTarget = AvatarColorTarget.PRIMARY;
    }

    public PlayerDto GetPlayer()
    {
        return _player;
    }

    public void SetName(string name)
    {
        if (_player == null) return;

        _player.name = name;
    }

    public void SetPrimaryColor(AvatarColorType color)
    {
        if (_player == null) return;
        if (_player.secondaryColor == color) return;

        _player.primaryColor = color;
    }

    public void SetSecondaryColor(AvatarColorType color)
    {
        if (_player == null) return;
        if (_player.primaryColor == color) return;

        _player.secondaryColor = color;
    }

    public void SetAvatarIcon(AvatarIconType avatarIcon)
    {
        if (_player == null) return;

        _player.avatarIcon = avatarIcon;
    }

    public AvatarColorType GetPrimaryColor()
    {
        return _player?.primaryColor ?? AvatarColorType.WHITE;
    }

    public AvatarColorType GetSecondaryColor()
    {
        return _player?.secondaryColor ?? AvatarColorType.BLACK;
    }

    public AvatarIconType GetAvatarIcon()
    {
        return _player?.avatarIcon ?? AvatarIconType.USER;
    }

    public void SetSelectedColorTarget(AvatarColorTarget target)
    {
        _selectedColorTarget = target;
    }

    public AvatarColorTarget GetSelectedColorTarget()
    {
        return _selectedColorTarget;
    }

    public AvatarColorType GetSelectedAvatarColor()
    {
        return _selectedColorTarget == AvatarColorTarget.PRIMARY
            ? GetPrimaryColor()
            : GetSecondaryColor();
    }

    public async Task SaveProfile()
    {
        if (_player == null)
        {
            throw new System.InvalidOperationException("Player not initialized");
        }

        var request = UpdateProfileRequestDto.FromPlayer(_player);

        await _httpService.UpdateProfile(request);
    }

    public async Task<UserStatisticsDto> GetUserTutorialsStatistics()
    {
        return await _httpService.GetUserTutorialsStatistics();
    }
}