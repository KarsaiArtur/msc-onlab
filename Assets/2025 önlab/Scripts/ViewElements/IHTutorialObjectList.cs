

using System;

[Serializable]
public class IHTutorialObjectList : IHViewElement
{
    public string TutorailObjectID { get; set; }
    public string Name { get; set; }

    public static IHTutorialObjectList fromData(TutorialObjectDto data)
    {
        return new IHTutorialObjectList
        {
            TutorailObjectID = data.id,
            Name = data.name
        };
    }

    public static IHTutorialObjectList fromId(string id)
    {
        return new IHTutorialObjectList
        {
            TutorailObjectID = id,
            Name = ""
        };
    }
}
