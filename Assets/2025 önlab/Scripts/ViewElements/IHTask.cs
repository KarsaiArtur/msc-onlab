using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class IHTask : IHViewElement
{
    public List<IHTaskStep> steps { get; set; } = new List<IHTaskStep>();
    public string title { get; set; }
    public bool completed { get; set; } = false;
}
