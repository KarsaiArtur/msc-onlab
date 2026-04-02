using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetAreaDto: IData
{
    public string id { get; }
    public bool isEdited { get; set; }
    public bool isNew = false;
    public Vector3Data position;
    public Vector3Data rotation;
    public Vector3Data scale;
    public string taskId;
    public string tagName;
    public bool isLocked;
    public bool isSelected;
    public int objectsInside;
    public int startingObjectsInside;
    public bool isActive = false;
    public DetectMode detectMode = DetectMode.DETECT_OBJECTS;

    public TargetAreaDto(string id, Vector3 position, Vector3 rotation, Vector3 scale, string taskID, string tagName, bool isLocked, bool isSelected, bool isEdited = false, bool isNew = false)
    {
        this.id = id;
        this.position = new Vector3Data(position);
        this.rotation = new Vector3Data(rotation);
        this.scale = new Vector3Data(scale);
        this.taskId = taskID;
        this.tagName = tagName;
        this.isLocked = isLocked;
        this.isSelected = isSelected;
        this.isEdited = isEdited;
        this.isNew = isNew;
    }

    public TargetAreaData ToData()
    {
        return new TargetAreaData
        (
            id,
            position.ToVector3(),
            rotation.ToVector3(),
            scale.ToVector3(),
            taskId,
            tagName,
            isLocked,
            isEdited
        );
    }
}
