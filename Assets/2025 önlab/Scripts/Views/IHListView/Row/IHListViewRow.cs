using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public abstract class IHListViewRow : MonoBehaviour
{
    public abstract void BuildRow(IHViewElement element);
    public abstract Task<List<IHViewElement>> GetElements();
    public virtual void InitListeners(InfoHub infoHub) {}
    public virtual void DisposeListeners() {}
}