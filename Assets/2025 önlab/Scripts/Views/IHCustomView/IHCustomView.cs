using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class IHCustomView : InfoHubView
{

    void Awake()
    {
    }

    public override void BuildView(List<IHViewElement> elementList)
    {
    }
    
    public override List<IHViewElement> GetElements()
    {
        return new();
    }
}
