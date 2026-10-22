using System;

[Serializable]
public class UpdateProfileRequestDto
{
    public string userName;
    public string primaryColor;
    public string secondaryColor;
    public string avatarIcon;

    public static UpdateProfileRequestDto FromPlayer(PlayerDto player)
    {
        return new UpdateProfileRequestDto
        {
            userName = player.name,
            primaryColor = player.primaryColor.ToString(),
            secondaryColor = player.secondaryColor.ToString(),
            avatarIcon = player.avatarIcon.ToString()
        };
    }
}