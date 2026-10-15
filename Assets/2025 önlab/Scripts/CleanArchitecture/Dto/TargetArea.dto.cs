using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetAreaDto: IData
{
    public string id;
    string IData.id => id;
    public string tutorialId;
    public bool isEdited;
    public bool isNew = false;
    public Vector3Data position;
    public Vector3Data rotation;
    public Vector3Data scale;
    public Vector3Data childScale;
    public string taskId;
    public string tagName;
    public bool isLocked;
    public bool isSelected;
    public HashSet<string> objectsInside = new HashSet<string>();
    public bool isActive = false;
    public DetectMode detectMode = DetectMode.DETECT_OBJECTS;
    public CollisionDetectMode collisionDetectMode = CollisionDetectMode.COLLIDE;
    public bool isVisible = false;
    public bool proportionalScale;
    public bool isCustomObjectPrefab;
    public string prefabId;

    public TargetAreaDto() {}

    public TargetAreaDto(string id, string tutorialId, Vector3 position, Vector3 rotation, Vector3 scale, Vector3 childScale, string taskId, string tagName, bool isLocked, bool isSelected, bool isCustomObjectPrefab, string prefabId, bool isEdited = false, bool isNew = false, DetectMode detectMode = DetectMode.DETECT_OBJECTS, CollisionDetectMode collisionDetectMode = CollisionDetectMode.COLLIDE, bool isVisible = false, bool proportionalScale = false)
    {
        this.id = id;
        this.tutorialId = tutorialId;
        this.position = new Vector3Data(position);
        this.rotation = new Vector3Data(rotation);
        this.scale = new Vector3Data(scale);
        this.childScale = new Vector3Data(childScale);
        this.taskId = taskId;
        this.tagName = tagName;
        this.isLocked = isLocked;
        this.isSelected = isSelected;
        this.isEdited = isEdited;
        this.isNew = isNew;
        this.detectMode = detectMode;
        this.collisionDetectMode = collisionDetectMode;
        this.isVisible = isVisible;
        this.isCustomObjectPrefab = isCustomObjectPrefab;
        this.prefabId = prefabId;
        this.proportionalScale = proportionalScale;
    }

    public TargetAreaData ToData()
    {
        return new TargetAreaData
        (
            id,
            tutorialId,
            position.ToVector3(),
            rotation.ToVector3(),
            scale.ToVector3(),
            childScale.ToVector3(),
            taskId,
            tagName,
            isLocked,
            isVisible,
            proportionalScale,
            prefabId,
            isCustomObjectPrefab,
            isEdited,
            isNew
        );
    }

    public static TargetAreaDto FromData(TargetAreaData data)
    {
        return new TargetAreaDto
        (
            data._id,
            data.tutorialId,
            data.position.ToVector3(),
            data.rotation.ToVector3(),
            data.scale.ToVector3(),
            data.childScale.ToVector3(),
            data.taskId,
            data.tagName,
            data.isLocked,
            false,
            data.isCustomObjectPrefab,
            data.prefabId,
            data.isEdited,
            data.isNew,
            data.detectMode,
            data.collisionDetectMode,
            data.isVisible,
            data.proportionalScale
        );
    }
}
