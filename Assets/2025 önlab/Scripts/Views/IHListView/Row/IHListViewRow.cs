using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public abstract class IHListViewRow : MonoBehaviour
{
    public abstract void BuildRow(IHViewElement element);
    public abstract Task<List<IHViewElement>> GetElements();
    public virtual void InitListenerRowListeners(IHListView listView) {}
    public virtual void InitListeners() {}
    public virtual void DisposeListenerRowListeners() {}
    public virtual void DestroyRow()
    {
        DisposeListeners();
        Destroy(gameObject); 
    }
    public virtual void DisposeListeners() {}
    public virtual void RowsLoaded(List<IHViewElement> elements) {}
    public virtual void BuildFinished(IHListView listView) {}
}