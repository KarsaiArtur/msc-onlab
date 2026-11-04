using System;
using UnityEngine;

[Serializable]
public class IHCustomObjectSizePreset : IHViewElement
{
    public IHCustomObject customObject;
    public int index;
    public Vector3Data scale;

    public string name => $"Preset {(char)('A' + index)}";
}