using System;
using UnityEngine;

[Serializable]
public class Vector3Data
{
    public float x;
    public float y;
    public float z;

    public Vector3Data(Vector3 vector3)
    {
        this.x = vector3.x;
        this.y = vector3.y;
        this.z = vector3.z;
    }

    public Vector3Data()
    {
    }

    public Vector3 ToVector3()
    {
        return new Vector3(x, y, z);
    }
}