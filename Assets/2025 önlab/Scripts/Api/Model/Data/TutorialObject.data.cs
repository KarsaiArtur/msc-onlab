using System;
using UnityEngine;

[Serializable]
public class TutorialObjectData
{
    public string _id { get; set; }
    public string tutorialId { get; set; }
    public string name;
    public bool isEdited = false;
    public bool isNew = false;
    public Vector3Data position;
    public Vector3Data rotation;
    public Vector3Data scale;
    public Vector3Data childScale;
    public string taskId;
    public string tagName;
    public bool isLocked;
    public bool useGravity;
    public bool holdableByPlayer;
    public bool isConvex;
    public bool phaseThrough;
    public bool isCustomObjectPrefab;
    public string prefabId;

    public TutorialObjectData(string id, string tutorialId, string name, Vector3 position, Vector3 rotation, Vector3 scale, Vector3 childScale, string taskID, string tagName, bool isLocked, bool useGravity, bool holdableByPlayer, bool phaseThrough, bool isConvex, bool isCustomObjectPrefab, string prefabId, bool isEdited, bool isNew)
    {
        this._id = id;
        this.tutorialId = tutorialId;
        this.name = name;
        this.position = new Vector3Data(position);
        this.rotation = new Vector3Data(rotation);
        this.scale = new Vector3Data(scale);
        this.childScale = new Vector3Data(childScale);
        this.taskId = taskID;
        this.tagName = tagName;
        this.isLocked = isLocked;
        this.useGravity = useGravity;
        this.holdableByPlayer = holdableByPlayer;
        this.phaseThrough = phaseThrough;
        this.isConvex = isConvex;
        this.isCustomObjectPrefab = isCustomObjectPrefab;
        this.prefabId = prefabId;
        this.isEdited = isEdited;
        this.isNew = isNew;
    }
}
