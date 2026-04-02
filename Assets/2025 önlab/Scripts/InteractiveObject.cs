using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using outline = OutlineFx;

public abstract class InteractiveObject : MonoBehaviour
{
    public string id;
    protected List<Renderer> renderers;
    [SerializeField] protected Color color;
    [SerializeField] protected GameObject ui;
    public string taskID;
    public string tagName;
    protected ObjectGrabInteractable grabInteractable;
    public bool isLocked = false;
    public bool proportionalScale = false;
    [SerializeField] Image toggleLockImage;
    [SerializeField] Image toggleProportionalScaleImage;
    protected Vector3 rotationEuler = Vector3.zero;
    public float uiYPosition = 0.35f;

    protected void Start()
    {
        Init();

        toggleLockImage.color = isLocked ? Color.green : Color.red;

        grabInteractable.yRotation = rotationEuler.y;
        transform.rotation = Quaternion.Euler(rotationEuler.x, rotationEuler.y, rotationEuler.z);
    }

    public void Update()
    {
        if (ui.activeSelf)
        {
            var tempV3 = Vector3.one * Vector3.Distance(Camera.main.transform.position, ui.transform.position) * 0.2f;
            tempV3 = new Vector3(Mathf.Clamp(tempV3.x, 0.1f, 0.3f), Mathf.Clamp(tempV3.y, 0.1f, 0.3f), 0.1f);
            ui.transform.localScale = new Vector3(tempV3.x * 0.5f / transform.localScale.x, tempV3.y * 0.5f / transform.localScale.y, 0.1f);

            ui.transform.localPosition = new Vector3(0, uiYPosition / transform.localScale.y, 0);

            //ui.transform.rotation = Quaternion.LookRotation(ui.transform.position - Camera.main.transform.position);
        }
    }

    protected virtual void Init()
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
        grabInteractable = GetComponent<ObjectGrabInteractable>();
    }

    public virtual void DeleteObject()
    {
        ObjectManager.Instance.SetActiveObject(null);
        GameObject.FindGameObjectWithTag("SelectTransformGizmo").GetComponent<SelectTransformGizmo>().DisableRuntimeTransformGameObj();
    }

    public void Deselect()
    {
        foreach (var renderer in renderers)
        {
            renderer.GetComponent<outline.OutlineFx>().enabled = false;
        }

        GameObject.FindGameObjectWithTag("SelectTransformGizmo").GetComponent<SelectTransformGizmo>().DisableRuntimeTransformGameObj();
        ui.SetActive(false);
    }

    public virtual void Select()
    {
        ObjectManager.Instance.SetActiveObject(this);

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
        var gizmo = GameObject.FindGameObjectWithTag("SelectTransformGizmo").GetComponent<SelectTransformGizmo>();
        gizmo.EnableRuntimeTransformGameObj(this.gameObject);
        gizmo.SetProportionalScale(proportionalScale);
    }

    public void ToggleTransformGizmoProportionalScale()
    {
        proportionalScale = !proportionalScale;
        GameObject.FindGameObjectWithTag("SelectTransformGizmo").GetComponent<SelectTransformGizmo>().SetProportionalScale(proportionalScale);
        toggleProportionalScaleImage.color = proportionalScale ? Color.green : Color.red;
    }

    public void ToggleIsLocked()
    {
        isLocked = !isLocked;
        grabInteractable.isLocked = isLocked;
        toggleLockImage.color = isLocked ? Color.green : Color.red;
    }

    public void SetTagName(string newTagName)
    {
        tagName = newTagName;
    }
}
