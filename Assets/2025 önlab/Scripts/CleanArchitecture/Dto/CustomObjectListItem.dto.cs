using System;
using System.Collections.Generic;

[Serializable]
public class CustomObjectListItemDto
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

    static public CustomObjectListItemDto FromView(IHCustomObject view)
    {
        return new CustomObjectListItemDto
        {
            _id = view._id,
            name = view.name,
            glbId = view.glbId,
            scale = view.scale,
            createdBy = view.createdBy,
            isPublic = view.isPublic,
            hasPhoto = view.hasPhoto,
            isOwned = view.isOwned,
            isAdded = view.isAdded,
            hasEditAccess = view.hasEditAccess,
            scalePresets = view.scalePresets
        };
    }
}