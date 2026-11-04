using System;
using UnityEngine;

[Serializable]
public class TutorialObjectDto : IData
{
    public string id;
    string IData.id => id;
    public string tutorialId;
    public bool isEdited;
    public bool isNew = false;
    public string name;
    public Vector3Data position;
    public Vector3Data rotation;
    public Vector3Data scale;
    public Vector3Data childScale;
    public string taskId;
    public string tagName;
    public bool isLocked;
    public bool useGravity;
    public CoopTaskPlayerType holdableByPlayer;
    public bool phaseThrough;
    public bool isConvex;
    public bool proportionalScale;
    public bool isSelected;
    public bool showTargetAreas;
    public bool isCustomObjectPrefab;
    public string prefabId;

    public TutorialObjectDto(string id, string tutorialId, string name, Vector3 position, Vector3 rotation, Vector3 scale, Vector3 childScale, string taskId, string tagName, bool isLocked, bool useGravity, CoopTaskPlayerType holdableByPlayer, bool phaseThrough, bool isConvex, bool proportionalScale, bool isCustomObjectPrefab, string prefabId, bool isEdited = false, bool isNew = false)
    {
        this.id = id;
        this.tutorialId = tutorialId;
        this.name = name;
        this.position = new Vector3Data(position);
        this.rotation = new Vector3Data(rotation);
        this.scale = new Vector3Data(scale);
        this.childScale = new Vector3Data(childScale);
        this.taskId = taskId;
        this.tagName = tagName;
        this.isLocked = isLocked;
        this.useGravity = useGravity;
        this.holdableByPlayer = holdableByPlayer;
        this.phaseThrough = phaseThrough;
        this.isConvex = isConvex;
        this.proportionalScale = proportionalScale;
        this.isCustomObjectPrefab = isCustomObjectPrefab;
        this.prefabId = prefabId;
        this.isEdited = isEdited;
        this.isNew = isNew;
        showTargetAreas = false;
    }

    public TutorialObjectDto() {}

    public TutorialObjectData ToData()
    {
        return new TutorialObjectData
        (
            id,
            tutorialId,
            name,
            position.ToVector3(),
            rotation.ToVector3(),
            scale.ToVector3(),
            childScale.ToVector3(),
            taskId,
            tagName,
            isLocked,
            useGravity,
            holdableByPlayer,
            phaseThrough,
            isConvex,
            proportionalScale,
            isCustomObjectPrefab,
            prefabId,
            isEdited,
            isNew
        );
    }

    public static TutorialObjectDto FromData(TutorialObjectData data)
    {
        return new TutorialObjectDto
        (
            data._id,
            data.tutorialId,
            data.name,
            data.position.ToVector3(),
            data.rotation.ToVector3(),
            data.scale.ToVector3(),
            data.childScale.ToVector3(),
            data.taskId,
            data.tagName,
            data.isLocked,
            data.useGravity,
            data.holdableByPlayer,
            data.phaseThrough,
            data.isConvex,
            data.proportionalScale,
            data.isCustomObjectPrefab,
            data.prefabId,
            data.isEdited,
            data.isNew
        );
    }
}