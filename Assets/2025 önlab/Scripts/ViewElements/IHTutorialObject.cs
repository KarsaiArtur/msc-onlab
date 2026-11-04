using System;
using UnityEngine;

[Serializable]
public class IHTutorialObject : IHViewElement
{
    public TutorialObject tutorialObject { get; set; }
    public Sprite tutorialObjectSprite { get; set; }
}
