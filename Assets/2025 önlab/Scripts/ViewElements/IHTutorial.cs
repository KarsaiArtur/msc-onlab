using System;
using System.Collections.Generic;

[Serializable]
public class IHTutorial : IHViewElement
{
    public List<IHTask>? tasks { get; set; } = new List<IHTask>();
    public string title { get; set; }
    public bool completed { get; set; } = false ;
    public string id { get; set; }
    public List<TutorialObjectData> tutorialObjects { get; set; }
}
