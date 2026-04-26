using System;
using System.Collections.Generic;

[Serializable]
public class IHTutorial : IHViewElement
{
    public List<IHTask> tasks { get; set; }
    public string title { get; set; }
    public string description { get; set; }
    public string id { get; set; }
    public DateTime lastModifiedAt { get; set; }
    public List<TutorialObjectDto> tutorialObjects { get; set; }
    public Vector3Data spawnPosition;
    public IHTutorial(string title, string description, List<IHTask> tasks)
    {
        this.title = title;
        this.description = description;
        this.tasks = tasks;
    }

    public TutorialDto ToTutorialData()
    {
        return new TutorialDto
        (
            title,
            description,
            id,
            lastModifiedAt,
            spawnPosition
        );
    }

    public static IHTutorial FromData(TutorialDto data)
    {
        var tutorial = new IHTutorial(data.title, data.description, new List<IHTask>());
        tutorial.id = data.id;
        tutorial.lastModifiedAt = data.lastModifiedAt;
        tutorial.spawnPosition = data.spawnPosition;
        return tutorial;
    }
}
