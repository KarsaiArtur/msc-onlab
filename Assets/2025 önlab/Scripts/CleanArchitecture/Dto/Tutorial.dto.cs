using System;

public class TutorialDto : IData
{
    public string id;
    string IData.id => id;
    public string title;
    public string description;
    public DateTime? localLastModifiedAt;
    public DateTime? serverLastModifiedAt;
    public Vector3Data spawnPosition;
    public bool isPlayable;
    public PlayerDto createdBy;
    public bool isOwned;
    public bool isAdded;
    public bool hasEditAccess;
    public bool isInstalled;
    public bool isUploaded;
    public bool isPublic;
    public bool isCoop;

    public TutorialDto() {}


    public TutorialDto(string title, string description, string _id, DateTime? localLastModifiedAt, DateTime? serverLastModifiedAt, Vector3Data spawnPosition, bool isPlayable, PlayerDto createdBy, bool isOwned, bool hasEditAccess, bool isAdded, bool isInstalled, bool isUploaded, bool isPublic, bool isCoop)
    {
        this.title = title;
        this.description = description;
        this.id = _id;
        this.serverLastModifiedAt = serverLastModifiedAt;
        this.localLastModifiedAt = localLastModifiedAt;
        this.spawnPosition = spawnPosition;
        this.isPlayable = isPlayable;
        this.createdBy = createdBy;
        this.isOwned = isOwned;
        this.isAdded = isAdded;
        this.hasEditAccess = hasEditAccess;
        this.isInstalled = isInstalled;
        this.isUploaded = isUploaded;
        this.isPublic = isPublic;
        this.isCoop = isCoop;
    }

    public TutorialDto(TutorialDto data, string title, string description)
    {
        this.title = title;
        this.description = description;
        this.id = data.id;
        this.localLastModifiedAt = data.localLastModifiedAt;
        this.serverLastModifiedAt = data.serverLastModifiedAt;
        this.spawnPosition = data.spawnPosition;
        this.isPlayable = data.isPlayable;
        this.createdBy = data.createdBy;
        this.isOwned = data.isOwned;
        this.isAdded = data.isAdded;
        this.hasEditAccess = data.hasEditAccess;
        this.isInstalled = data.isInstalled;
        this.isUploaded = data.isUploaded;
        this.isPublic = data.isPublic;
        this.isCoop = data.isCoop;
    }
    
    public TutorialData ToData()
    {
        return new TutorialData
        (
            title,
            description,
            id,
            localLastModifiedAt,
            spawnPosition,
            isPlayable,
            PlayerDto.ToData(createdBy),
            isPublic,
            isCoop
        );
    }

    public static TutorialDto FromView(IHTutorial viewData)
    {
        return new TutorialDto
        (
            viewData.title,
            viewData.description,
            viewData.id,
            viewData.localLastModifiedAt,
            viewData.serverLastModifiedAt,
            viewData.spawnPosition,
            viewData.isPlayable,
            viewData.createdBy,
            viewData.isOwned,
            viewData.hasEditAccess,
            viewData.isAdded,
            viewData.isInstalled,
            viewData.isUploaded,
            viewData.isPublic,
            viewData.isCoop
        );
    }

    public static TutorialDto FromListItemDto(TutorialListItemDto serverData, TutorialData localData)
    {
        return new TutorialDto
        {
            id = localData?._id ?? serverData?._id,
            title = localData?.title ?? serverData?.title,
            description = localData?.description ?? serverData?.description,
            serverLastModifiedAt = serverData?.lastModifiedAt,
            localLastModifiedAt = localData?.lastModifiedAt,
            spawnPosition = localData?.spawnPosition ?? serverData?.spawnPosition,
            createdBy = PlayerDto.FromData(localData?.createdBy) ?? PlayerDto.FromData(serverData?.createdBy),
            isPlayable = localData?.isPlayable ?? serverData?.isPlayable ?? false,
            isAdded = serverData?.isAdded ?? false,
            isInstalled = localData != null,
            isUploaded = serverData != null,
            hasEditAccess = serverData?.hasEditAccess ?? false,
            isOwned = serverData?.isOwned ?? true,
            isPublic = serverData?.isPublic ?? false,
            isCoop = serverData?.isCoop ?? false,
        };
    }
}