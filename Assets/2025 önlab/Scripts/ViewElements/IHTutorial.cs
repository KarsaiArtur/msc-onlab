using System;
using System.Collections.Generic;

[Serializable]
public class IHTutorial : IHViewElement
{
    public string title { get; set; }
    public string description { get; set; }
    public string id { get; set; }
    public DateTime lastModifiedAt { get; set; }
    public List<TutorialObjectDto> tutorialObjects { get; set; }
    public Vector3Data spawnPosition;
    public bool isPlayable { get; set; }
    public IHTutorial(string title, string description, bool isPlayable)
    {
        this.title = title;
        this.description = description;
        this.isPlayable = isPlayable;
    }

    public TutorialDto ToTutorialData()
    {
        return new TutorialDto
        (
            title,
            description,
            id,
            lastModifiedAt,
            spawnPosition,
            isPlayable
        );
    }

    public static IHTutorial FromData(TutorialDto data)
    {
        var tutorial = new IHTutorial(data.title, data.description, data.isPlayable)
        {
            id = data.id,
            lastModifiedAt = data.lastModifiedAt,
            spawnPosition = data.spawnPosition
        };
        return tutorial;
    }
}
