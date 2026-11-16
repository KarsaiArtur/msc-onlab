using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "PingVisualCollection",
    menuName = "Pings/Ping Visual Collection"
)]
public class PingVisualCollection : ScriptableObject
{
    [SerializeField] private List<PingVisual> visuals = new();

    public IReadOnlyList<PingVisual> Visuals => visuals;

    public PingVisual GetVisual(PingType type)
    {
        return visuals.Find(
            visual => visual != null && visual.Type == type
        );
    }
}