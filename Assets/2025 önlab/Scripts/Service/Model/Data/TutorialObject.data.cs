using System;
using UnityEngine;

[Serializable]
public class TutorialObjectData : IData
{
    public string Id { get; set; }
    public string name;
    public Vector3Data position;
    public Vector3Data rotation;
    public Vector3Data scale;
    public string taskID;
    public string tagName;
    public bool isLocked;
    public bool useGravity;
    public bool holdableByPlayer;
    public bool phaseThrough;
    public bool isSelected;

    public TutorialObjectData(string id, string name, Vector3 position, Vector3 rotation, Vector3 scale, string taskID, string tagName, bool isLocked, bool useGravity, bool holdableByPlayer, bool phaseThrough)
    {
        this.Id = id;
        this.name = name;
        this.position = new Vector3Data(position);
        this.rotation = new Vector3Data(rotation);
        this.scale = new Vector3Data(scale);
        this.taskID = taskID;
        this.tagName = tagName;
        this.isLocked = isLocked;
        this.useGravity = useGravity;
        this.holdableByPlayer = holdableByPlayer;
        this.phaseThrough = phaseThrough;
    }
}
