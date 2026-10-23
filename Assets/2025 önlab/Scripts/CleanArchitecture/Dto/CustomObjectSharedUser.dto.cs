using System;

[Serializable]
public class CustomObjectSharedUserDto: IData
{
    string IData.id => user._id;
    public CachedUserData user;
    public TutorialAccessLevel accessLevel;
}