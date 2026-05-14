using System;
using UnityEngine;

public class TransformChangedEventArgs : EventArgs
{
    public Vector3 childScale;
    public string objectId;

    public TransformChangedEventArgs(Vector3 childScale, string objectId)
    {
        this.childScale = childScale;
        this.objectId = objectId;
    }
}