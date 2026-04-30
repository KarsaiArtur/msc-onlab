using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using outline = OutlineFx;

public abstract class InteractiveObject : MonoBehaviour
{
    public void OnSelectedChanged(SelectedChangedEventArgs args)
    {
        var isObjectSelected = args.objectId == id;
        ui.SetActive(isObjectSelected);
        foreach (var renderer in renderers)
        {
            renderer.GetComponent<outline.OutlineFx>().enabled = isObjectSelected;
        }

        if (isObjectSelected) {
            SelectTransformGizmo.Instance.DisableRuntimeTransformGameObj();
        }
    }

    public void OnLockedChanged(LockedChangedEventArgs args)
    {
        if (args.objectId == id) {
            grabInteractable.isLocked = args.isLocked;
            toggleLockImage.color = args.isLocked ? Color.green : Color.red;
        }
    }

    //********************************************************************************
    public string id;
    protected List<Renderer> renderers;
    [SerializeField] protected Color color;
    [SerializeField] protected GameObject ui;
/*
    public string taskID;
    public string tagName;
    protected ObjectGrabInteractable grabInteractable;
    public bool isLocked = false;
    public bool proportionalScale = false;
    [SerializeField] Image toggleLockImage;
    [SerializeField] Image toggleProportionalScaleImage;
    protected Vector3 rotationEuler = Vector3.zero;
*/
    public float uiYPosition = 0.35f;
    public ObjectGrabInteractable grabInteractable;
    [SerializeField] protected Image toggleLockImage;
    protected Vector3 rotationEuler = Vector3.zero;
    [SerializeField] GameObject childGameObject;
    Vector3 startScale;
    BoxCollider boxCollider;

    protected void Start()
    {
        Init();

        grabInteractable.yRotation = rotationEuler.y;
        transform.rotation = Quaternion.Euler(rotationEuler.x, rotationEuler.y, rotationEuler.z);

        startScale = transform.localScale;
        boxCollider = GetComponent<BoxCollider>();
    }

    public void Update()
    {
        if (ui.activeSelf)
        {
            var camera = GameObject.FindAnyObjectByType<Camera>();
            if (camera == null)
            {
                return;
            }
            var tempV3 = Vector3.one * Vector3.Distance(camera.transform.position, ui.transform.position) * 0.2f;
            tempV3 = new Vector3(Mathf.Clamp(tempV3.x, 0.1f, 0.3f), Mathf.Clamp(tempV3.y, 0.1f, 0.3f), 0.1f);
            ui.transform.localScale = new Vector3(tempV3.x * 0.5f / transform.localScale.x, tempV3.y * 0.5f / transform.localScale.y, 0.1f);

            ui.transform.localPosition = new Vector3(0, uiYPosition / transform.localScale.y, 0);

            //ui.transform.localRotation = Quaternion.Euler(transform.rotation.eulerAngles.x, -transform.rotation.eulerAngles.y, -transform.rotation.eulerAngles.z);

            ui.transform.rotation = Quaternion.LookRotation(ui.transform.position - camera.transform.position);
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
        GameObject.FindGameObjectWithTag("SelectTransformGizmo").GetComponent<SelectTransformGizmo>().DisableRuntimeTransformGameObj();
    }

    public virtual void Select()
    {
    }
    public virtual void Deselect()
    {
        SetTransform();
    }

    public virtual void OnGrab()
    {
        Select();
    }

    public virtual void OnRelease()
    {
        SetTransform();
    }

    public virtual void SetTransform()
    {
/*
        var gizmo = GameObject.FindGameObjectWithTag("SelectTransformGizmo").GetComponent<SelectTransformGizmo>();
        gizmo.EnableRuntimeTransformGameObj(this.gameObject);
        gizmo.SetProportionalScale(proportionalScale);
    }

    public void ToggleTransformGizmoProportionalScale()
    {
        proportionalScale = !proportionalScale;
        GameObject.FindGameObjectWithTag("SelectTransformGizmo").GetComponent<SelectTransformGizmo>().SetProportionalScale(proportionalScale);
        toggleProportionalScaleImage.color = proportionalScale ? Color.green : Color.red;
*/
    }

    public virtual void ToggleTransformGizmo()
    {
        Debug.Log("startScale: " + startScale + " transform.localScale: " + transform.localScale + " gameObject: " + childGameObject.transform.localScale);
        childGameObject.transform.localScale += new Vector3(
            (transform.localScale.x - startScale.x) * childGameObject.transform.localScale.x / startScale.x,
            (transform.localScale.y - startScale.y) * childGameObject.transform.localScale.y / startScale.y,
            (transform.localScale.z - startScale.z) * childGameObject.transform.localScale.z / startScale.z);

        boxCollider.size = new Vector3(
            boxCollider.size.x * transform.localScale.x / startScale.x,
            boxCollider.size.y * transform.localScale.y / startScale.y,
            boxCollider.size.z * transform.localScale.z / startScale.z);

        transform.localScale = startScale;
        Debug.Log("startScale: " + startScale + " transform.localScale: " + transform.localScale + " gameObject: " + childGameObject.transform.localScale);

        //GameObject.FindGameObjectWithTag("SelectTransformGizmo").GetComponent<SelectTransformGizmo>().EnableRuntimeTransformGameObj(this.gameObject);
        SetTransform();
    }
}
