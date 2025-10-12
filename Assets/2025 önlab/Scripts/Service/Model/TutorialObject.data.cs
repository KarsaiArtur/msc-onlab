using System;
using UnityEngine;

[Serializable]
public class TutorialObjectData
{
    public string name;
    public string description;
    public Vector3Data position;
    public Vector3Data rotation;
    public Vector3Data scale;
    
    public TutorialObjectData(string name, string description, Vector3 position, Vector3 rotation, Vector3 scale)
    {
        this.name = name;
        this.description = description;
        this.position = new Vector3Data(position);
        this.rotation = new Vector3Data(rotation);
        this.scale = new Vector3Data(scale);
    }
}
