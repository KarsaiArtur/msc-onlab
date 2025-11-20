using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using Unity.VisualScripting;

[Serializable]
public class IHTutorialList : IHViewElement
{
    public string title { get; set; }
    public bool isDownloaded { get; set; } = false ;
    public bool isLocalOnly { get; set; } = false ;
    public string id { get; set; }
    public DateTime lastModifiedAt { get; set; }
    public IHTutorial downloadedTutorial { get; set; }

    public static IHTutorialList FromTutorialSimple(IHTutorialSimple tutorialSimple)
    {
        var tutorialList = new IHTutorialList();
        tutorialList.isDownloaded = false;
        tutorialList.isLocalOnly = false;
        tutorialList.id = tutorialSimple.id;
        tutorialList.title = tutorialSimple.title;
        tutorialList.lastModifiedAt = tutorialSimple.lastModifiedAt;
        return tutorialList;
    }
}
