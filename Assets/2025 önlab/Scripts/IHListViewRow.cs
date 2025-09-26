using UnityEngine;

public abstract class IHListViewRow : MonoBehaviour
{
    public abstract void BuildRow(IHViewElement element);
}