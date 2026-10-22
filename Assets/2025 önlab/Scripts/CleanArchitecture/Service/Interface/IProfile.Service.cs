using System.Threading.Tasks;
using UnityEngine;

public interface IProfileService
{
    void SetPlayer(PlayerDto player);
    PlayerDto GetPlayer();

    void SetName(string name);

    void SetPrimaryColor(AvatarColorType color);
    void SetSecondaryColor(AvatarColorType color);
    void SetAvatarIcon(AvatarIconType avatarIcon);
    void SetSelectedColorTarget(AvatarColorTarget target);

    AvatarColorType GetPrimaryColor();
    AvatarColorType GetSecondaryColor();
    AvatarIconType GetAvatarIcon();
    AvatarColorTarget GetSelectedColorTarget();
    AvatarColorType GetSelectedAvatarColor();
    Task SaveProfile();
    Task<UserStatisticsDto> GetUserTutorialsStatistics();
}