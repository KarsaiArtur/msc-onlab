using System;
using System.Collections.Generic;

[Serializable]
public class IHTutorialSimple
{
    public string title { get; set; }
    public string id { get; set; }
    public DateTime lastModifiedAt { get; set; }

    public static IHTutorialSimple FromTutorialList(IHTutorialList tutorialList)
    {
        var tutorialSimple = new IHTutorialSimple();
        tutorialSimple.id = tutorialList.id;
        tutorialSimple.title = tutorialList.title;
        tutorialSimple.lastModifiedAt = tutorialList.lastModifiedAt;
        return tutorialSimple;
    }
}
