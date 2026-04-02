using System;
using System.Collections.Generic;

public class TutorialDto : IData
{
    public string title { get; set; }
    public string description { get; set; }
    public string id { get; set; }
    public DateTime lastModifiedAt { get; set; }
    public Vector3Data spawnPosition;

    public TutorialDto(string title, string description, string _id, DateTime lastModifiedAt, Vector3Data spawnPosition)
    {
        this.title = title;
        this.description = description;
        this.id = _id;
        this.lastModifiedAt = lastModifiedAt;
        this.spawnPosition = spawnPosition;
    }
    
    public TutorialData ToData()
    {
        return new TutorialData
        (
            title,
            description,
            id,
            lastModifiedAt,
            spawnPosition
        );
    }
}