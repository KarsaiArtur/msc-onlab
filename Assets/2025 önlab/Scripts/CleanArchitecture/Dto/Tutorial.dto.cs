using System;
using System.Collections.Generic;

public class TutorialDto : IData
{
    public string id;
    string IData.id => id;
    public string title;
    public string description;
    public DateTime lastModifiedAt;
    public Vector3Data spawnPosition;
    public bool isPlayable;

    public TutorialDto() {}

    public TutorialDto(string title, string description, string _id, DateTime lastModifiedAt, Vector3Data spawnPosition, bool isPlayable)
    {
        this.title = title;
        this.description = description;
        this.id = _id;
        this.lastModifiedAt = lastModifiedAt;
        this.spawnPosition = spawnPosition;
        this.isPlayable = isPlayable;
    }

    public TutorialDto(TutorialDto data, string title, string description)
    {
        this.title = title;
        this.description = description;
        this.id = data.id;
        this.lastModifiedAt = data.lastModifiedAt;
        this.spawnPosition = data.spawnPosition;
        this.isPlayable = data.isPlayable;
    }

    public static TutorialDto FromData(TutorialData data)
    {
        return new TutorialDto
        (
            data.title,
            data.description,
            data._id,
            data.lastModifiedAt,
            data.spawnPosition,
            data.isPlayable
        );
    }
    
    public TutorialData ToData()
    {
        return new TutorialData
        (
            title,
            description,
            id,
            lastModifiedAt,
            spawnPosition,
            isPlayable
        );
    }

    public static TutorialDto FromView(IHTutorial data)
    {
        return new TutorialDto
        (
            data.title,
            data.description,
            data.id,
            data.lastModifiedAt,
            data.spawnPosition,
            data.isPlayable
        );
    }
}