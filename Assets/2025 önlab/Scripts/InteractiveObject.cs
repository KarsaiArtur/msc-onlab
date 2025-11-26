using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using outline = OutlineFx;

public abstract class InteractiveObject : MonoBehaviour
{
    public string id;
    protected List<Renderer> renderers;
    [SerializeField] protected Color color;
    [SerializeField] protected GameObject ui;
    public string taskID;
    public string tagName;

    protected void Start()
    {
        renderers = new List<Renderer>(GetComponentsInChildren<MeshRenderer>());
        List<Renderer> renderers2 = new List<Renderer>(GetComponentsInChildren<SkinnedMeshRenderer>());

        foreach (var renderer in renderers)
        {
            var outline = renderer.GetComponent<outline.OutlineFx>();
            outline ??= renderer.AddComponent<outline.OutlineFx>();
            outline.enabled = false;
            outline.Color = color;
        }
        foreach (var renderer in renderers2)
        {
            var outline = renderer.GetComponent<outline.OutlineFx>();
            outline ??= renderer.AddComponent<outline.OutlineFx>();
            outline.enabled = false;
            outline.Color = color;
        }

        renderers2.ForEach(r => renderers.Add(r));
    }

    public abstract void DeleteObject();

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

    public virtual void OnGrab()
    {
        Select();
    }

    public virtual void OnRelease()
    {

    }

    public void ToggleTransformGizmo()
    {
        GameObject.FindGameObjectWithTag("SelectTransformGizmo").GetComponent<SelectTransformGizmo>().EnableRuntimeTransformGameObj(this.gameObject);
    }

    public void SetTagName(string newTagName)
    {
        tagName = newTagName;
    }
}
