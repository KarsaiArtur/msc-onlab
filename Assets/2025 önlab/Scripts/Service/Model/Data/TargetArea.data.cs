using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetAreaData: IData
{
    public string id { get; }
    public bool isEdited { get; set; }
    public Vector3Data position;
    public Vector3Data rotation;
    public Vector3Data scale;
    public string taskId;
    public string tagName;
    public bool isLocked;
    public DetectMode detectMode = DetectMode.DETECT_OBJECTS;

    public TargetAreaData(string id, Vector3 position, Vector3 rotation, Vector3 scale, string taskID, string tagName, bool isLocked, bool isEdited = false)
    {
        this.id = id;
        this.position = new Vector3Data(position);
        this.rotation = new Vector3Data(rotation);
        this.scale = new Vector3Data(scale);
        this.taskId = taskID;
        this.tagName = tagName;
        this.isLocked = isLocked;
        this.isEdited = isEdited;
    }
}
