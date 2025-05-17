using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

public class ItemObject : MonoBehaviour
{
    public Dictionary<string, object> itemProperties;
    public string ItemName { set; get; }

    virtual public void InitProperties()
    {
        itemProperties = new Dictionary<string, object>();
    }
}
