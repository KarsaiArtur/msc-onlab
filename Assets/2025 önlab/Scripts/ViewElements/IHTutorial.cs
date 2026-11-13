using System;
using UnityEngine;

[Serializable]
public class IHTutorial : IHViewElement
{
    public string title { get; set; }
    public string description { get; set; }
    public string id { get; set; }
    public DateTime? serverLastModifiedAt { get; set; }
    public DateTime? localLastModifiedAt { get; set; }
    public Vector3Data spawnPosition;
    public bool isPlayable { get; set; }
    public CachedUserData createdBy { get; set; }
    public bool isNew { get; set; }
    public bool isOwned { get; set; }
    public bool hasEditAccess { get; set; }
    public bool isAdded { get; set; }
    public bool isInstalled { get; set; }
    public bool isUploaded { get; set; }
    public bool isPublic { get; set; }
    public Sprite previewImage { get; set; }
    public bool isCoop { get; set; }
    public bool isFinalized { get; set; }

    public IHTutorial(string title, string description, bool isPlayable)
    {
        this.title = title;
        this.description = description;
        this.isPlayable = isPlayable;
    }

    public static IHTutorial FromDto(TutorialDto tutorialDto)
    {
        return new IHTutorial(tutorialDto.title, tutorialDto.description, tutorialDto.isPlayable)
        {
            id = tutorialDto.id,
            serverLastModifiedAt = tutorialDto?.serverLastModifiedAt,
            localLastModifiedAt = tutorialDto?.localLastModifiedAt,
            spawnPosition = tutorialDto.spawnPosition,
            createdBy = tutorialDto.createdBy,
            isOwned = tutorialDto.isOwned,
            isAdded = tutorialDto.isAdded,
            hasEditAccess = tutorialDto.hasEditAccess,
            previewImage = null,
            isNew = false,
            isInstalled = tutorialDto.isInstalled,
            isUploaded = tutorialDto.isUploaded,
            isPublic = tutorialDto.isPublic,
            isCoop = tutorialDto.isCoop,
            isFinalized = tutorialDto.isFinalized
        };
    }
}
