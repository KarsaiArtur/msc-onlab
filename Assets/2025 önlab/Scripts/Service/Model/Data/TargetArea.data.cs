using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetAreaData
{
    public string _id { get; }
    public string tutorialId { get; set; }
    public Vector3Data position;
    public Vector3Data rotation;
    public Vector3Data scale;
    public string taskId;
    public string tagName;
    public bool isLocked;
    public DetectMode detectMode = DetectMode.DETECT_OBJECTS;

    public TargetAreaData(string id, string tutorialId, Vector3 position, Vector3 rotation, Vector3 scale, string taskID, string tagName, bool isLocked)
    {
        this._id = id;
        this.tutorialId = tutorialId;
        this.position = new Vector3Data(position);
        this.rotation = new Vector3Data(rotation);
        this.scale = new Vector3Data(scale);
        this.taskId = taskID;
        this.tagName = tagName;
        this.isLocked = isLocked;
    }
}
