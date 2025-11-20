using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class IHTask : IHViewElement
{
    //public List<IHTaskStep> steps { get; set; } = new List<IHTaskStep>();
    public string id { get; set; }
    public string title { get; set; }
    public bool completed { get; set; } = false;
    public string description { get; set; }
    public string imagePath { get; set; }

    public List<TargetArea> targetAreas { get; set; } = new List<TargetArea>();
    public string tagName { get; set; }
    public int targetNumber { get; set; } = 0;
    public bool putObjects { get; set; } = true;
}
