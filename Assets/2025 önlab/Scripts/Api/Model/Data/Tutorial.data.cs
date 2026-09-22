using System;
using System.Collections.Generic;

public class TutorialData
{
    public string title { get; set; }
    public string description { get; set; }
    public string _id { get; set; }
    public DateTime lastModifiedAt { get; set; }
    public Vector3Data spawnPosition;
    public bool isPlayable { get; set; }

    public TutorialData(string title, string description, string _id, DateTime lastModifiedAt, Vector3Data spawnPosition, bool isPlayable)
    {
        this.title = title;
        this.description = description;
        this._id = _id;
        this.lastModifiedAt = lastModifiedAt;
        this.spawnPosition = spawnPosition;
        this.isPlayable = isPlayable;
    }
}
