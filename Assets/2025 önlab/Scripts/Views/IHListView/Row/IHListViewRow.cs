using System.Collections.Generic;
using UnityEngine;

public abstract class IHListViewRow : MonoBehaviour
{
    public abstract void BuildRow(IHViewElement element);
    public abstract List<IHViewElement> GetElements();
}