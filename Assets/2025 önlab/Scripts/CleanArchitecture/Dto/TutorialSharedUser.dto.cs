using System;

[Serializable]
public class TutorialSharedUserDto : IData
{
    string IData.id => user._id;
    public CachedUserData user;
    public TutorialAccessLevel accessLevel;
}