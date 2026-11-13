using System;

public class TutorialListItemDto : IData
{
    public string _id;
    string IData.id => _id;
    public string title;
    public string description;
    public DateTime? lastModifiedAt;
    public Vector3Data spawnPosition;
    public bool isPlayable;
    public CachedUserData createdBy;
    public bool isOwned;
    public bool isAdded;
    public bool hasEditAccess;
    public bool isInstalled;
    public bool isPublic;
    public bool hasPreviewImage;
    public bool isCoop;
    public bool isFinalized;

    public TutorialListItemDto() {}


    public TutorialListItemDto(string title, string description, string _id, DateTime? lastModifiedAt, Vector3Data spawnPosition, bool isPlayable, CachedUserData createdBy, bool isOwned, bool isAdded, bool hasEditAccess, bool isInstalled, bool isPublic, bool hasPreviewImage, bool isCoop, bool isFinalized)
    {
        this.title = title;
        this.description = description;
        this._id = _id;
        this.lastModifiedAt = lastModifiedAt;
        this.spawnPosition = spawnPosition;
        this.isPlayable = isPlayable;
        this.createdBy = createdBy;
        this.isOwned = isOwned;
        this.isAdded = isAdded;
        this.hasEditAccess = hasEditAccess;
        this.isInstalled = isInstalled;
        this.isPublic = isPublic;
        this.hasPreviewImage = hasPreviewImage;
        this.isCoop = isCoop;
        this.isFinalized = isFinalized;
    }
}