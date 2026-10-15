using System;

public class TutorialData
{
    public string title { get; set; }
    public string description { get; set; }
    public string _id { get; set; }
    public DateTime? lastModifiedAt { get; set; }
    public Vector3Data spawnPosition;
    public bool isPlayable { get; set; }
    public CachedUserData createdBy { get; set; }
    public bool isPublic { get; set; }
    public bool isCoop { get; set; }

    public TutorialData(string title, string description, string _id, DateTime? lastModifiedAt, Vector3Data spawnPosition, bool isPlayable, CachedUserData createdBy, bool isPublic, bool isCoop)
    {
        this.title = title;
        this.description = description;
        this._id = _id;
        this.lastModifiedAt = lastModifiedAt;
        this.spawnPosition = spawnPosition;
        this.isPlayable = isPlayable;
        this.createdBy = createdBy;
        this.isPublic = isPublic;
        this.isCoop = isCoop;
    }
}
