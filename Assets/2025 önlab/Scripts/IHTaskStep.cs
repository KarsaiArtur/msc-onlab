using System;


[Serializable]
public class IHTaskStep
{
    public string description { get; set; }
    public bool completed { get; set; } = false;
}
