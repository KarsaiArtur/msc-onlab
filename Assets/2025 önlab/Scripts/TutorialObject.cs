
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using outline = OutlineFx;

public class TutorialObject : MonoBehaviour
{
    List<Renderer> renderers;
    [SerializeField] Color color;
    public bool isLocked = false;
    public bool useGravity = false;
    public bool phaseThrough = false;
    public bool holdableByPlayer = false;
    [SerializeField] GameObject ui;

    void Start()
    {
        renderers = new List<Renderer>(GetComponentsInChildren<MeshRenderer>());
        List<Renderer> renderers2 = new List<Renderer>(GetComponentsInChildren<SkinnedMeshRenderer>());

        foreach (var renderer in renderers)
        {
            var outline = renderer.AddComponent<outline.OutlineFx>();
            outline.enabled = false;
            outline.Color = color;
        }
        foreach (var renderer in renderers2)
        {
            var outline = renderer.AddComponent<outline.OutlineFx>();
            outline.enabled = false;
            outline.Color = color;
        }

        renderers2.ForEach(r => renderers.Add(r));
    }

    void Update()
    {

    }

    public void DeleteObject()
    {
        ObjectManager.Instance.DestroyObject(this);
    }

    public void Deselect()
    {
        foreach (var renderer in renderers)
        {
            renderer.GetComponent<outline.OutlineFx>().enabled = false;
        }

        ui.SetActive(false);
    }

    public void Select()
    {
        foreach (var renderer in renderers)
        {
            renderer.GetComponent<outline.OutlineFx>().enabled = true;
        }

        ui.SetActive(true);
    }

    public void OnGrab()
    {
        Select();
    }

    public void OnRelease()
    {
        
    }

    public void TurnOffCollider()
    {
    }
}
