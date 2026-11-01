

using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class IHCustomObject : IHViewElement
{
    public string _id;
    public string name;
    public string glbId;
    public Vector3Data scale;
    public CachedUserData createdBy;
    public bool isPublic;
    public bool hasPhoto;
    public bool isOwned;
    public bool isAdded;
    public bool hasEditAccess;
    public List<Vector3Data> scalePresets = new();

    public static IHCustomObject FromListDto(CustomObjectListItemDto customObjectListItemDto)
    {
        return new IHCustomObject
        {
            _id = customObjectListItemDto._id,
            name = customObjectListItemDto.name,
            glbId = customObjectListItemDto.glbId,
            scale = customObjectListItemDto.scale,
            createdBy = customObjectListItemDto.createdBy,
            isPublic = customObjectListItemDto.isPublic,
            hasPhoto = customObjectListItemDto.hasPhoto,
            isOwned = customObjectListItemDto.isOwned,
            isAdded = customObjectListItemDto.isAdded,
            hasEditAccess = customObjectListItemDto.hasEditAccess,
            scalePresets = customObjectListItemDto.scalePresets
        };
    }

    public static CustomObjectListItemDto ToListDto(IHCustomObject customObject)
    {
        return new CustomObjectListItemDto
        {
            _id = customObject._id,
            name = customObject.name,
            glbId = customObject.glbId,
            scale = customObject.scale,
            createdBy = customObject.createdBy,
            isPublic = customObject.isPublic,
            hasPhoto = customObject.hasPhoto,
            isOwned = customObject.isOwned,
            isAdded = customObject.isAdded,
            hasEditAccess = customObject.hasEditAccess,
            scalePresets = customObject.scalePresets
        };
    }
}
