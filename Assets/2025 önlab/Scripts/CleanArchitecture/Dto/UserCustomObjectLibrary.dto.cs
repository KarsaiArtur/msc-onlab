using System;
using System.Collections.Generic;

[Serializable]
public class UserCustomObjectLibraryDto
{
    public string _id;
    public string userId;
    public string customObjectId;
    public TutorialAccessLevel accessLevel;
    public bool isShared;
    public List<Vector3Data> scalePresets = new();
}