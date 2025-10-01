using System;


[Serializable]
public class IHTaskStep : IHViewElement
{
    public string description { get; set; }
    public bool completed { get; set; } = false;
    public string imagePath { get; set; }
}
