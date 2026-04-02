using System.Collections.Generic;
using UnityEngine;

public abstract class IHGridViewGrid : MonoBehaviour
{
    public abstract void BuildGrid(IHViewElement element);
    public abstract List<IHViewElement> GetElements();
    public virtual void InitListeners(InfoHub infoHub) {}
}