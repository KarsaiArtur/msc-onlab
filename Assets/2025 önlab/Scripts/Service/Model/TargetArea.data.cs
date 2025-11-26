using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetAreaData
{
    public string id;
    public Vector3Data position;
    public Vector3Data rotation;
    public Vector3Data scale;

    public TargetAreaData(string id, Vector3 position, Vector3 rotation, Vector3 scale)
    {
        this.id = id;
        this.position = new Vector3Data(position);
        this.rotation = new Vector3Data(rotation);
        this.scale = new Vector3Data(scale);
    }
}
