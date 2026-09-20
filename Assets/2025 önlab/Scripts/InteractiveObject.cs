using Mirror;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
//using outline = OutlineFx;

public abstract class InteractiveObject : NetworkBehaviour
{
    public void OnSelectedChanged(SelectedChangedEventArgs args)
    {
        if (isGizmoEnabled)
        {
            isGizmoEnabled = false;
            var childScale = SetScale();
            SetTransform(childScale);
        }
        var isObjectSelected = args.objectId == id;
        ui.SetActive(isObjectSelected);
        /*foreach (var renderer in renderers)
        {
            renderer.GetComponent<outline.OutlineFx>().enabled = isObjectSelected;
        }*/

        if (isObjectSelected)
        {
            SelectTransformGizmo.Instance.DisableRuntimeTransformGameObj();
        }
    }

    public void OnLockedChanged(LockedChangedEventArgs args)
    {
        if (args.objectId == id)
        {
            grabInteractable.isLocked = args.isLocked;
            toggleLockImage.color = args.isLocked ? Color.green : Color.red;
        }
    }

    //********************************************************************************
    [SyncVar] public string id;
    [SyncVar] public string prefabName;
    //protected List<Renderer> renderers;
    [SerializeField] protected Color color;
    [SerializeField] protected GameObject ui;
    public bool proportionalScale = false;
    [SerializeField] Image toggleProportionalScaleImage;
    /*
        public string taskID;
        public string tagName;
        protected ObjectGrabInteractable grabInteractable;
        public bool isLocked = false;
        [SerializeField] Image toggleLockImage;
        protected Vector3 rotationEuler = Vector3.zero;
    */
    public float uiYPosition = 0.35f;
    public ObjectGrabInteractable grabInteractable;
    [SerializeField] protected Image toggleLockImage;
    protected Vector3 rotationEuler = Vector3.zero;
    [SerializeField] public GameObject childGameObject;
    Vector3 startScale;
    bool isGizmoEnabled = false;
    //BoxCollider boxCollider;

    protected void Start()
    {
        Init();

        grabInteractable.yRotation = rotationEuler.y;
        transform.rotation = Quaternion.Euler(rotationEuler.x, rotationEuler.y, rotationEuler.z);

        startScale = transform.localScale;
        //boxCollider = GetComponent<BoxCollider>();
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
        /*renderers = new List<Renderer>(GetComponentsInChildren<MeshRenderer>());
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

        renderers2.ForEach(r => renderers.Add(r));*/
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
        SetTransform(childGameObject.transform.localScale);
    }

    public virtual void OnGrab()
    {
        Select();
    }

    public virtual void OnRelease()
    {
        SetTransform(childGameObject.transform.localScale);
    }

    public virtual void SetTransform(Vector3 childScale)
    {
        //var gizmo = GameObject.FindGameObjectWithTag("SelectTransformGizmo").GetComponent<SelectTransformGizmo>();
        //gizmo.EnableRuntimeTransformGameObj(this.gameObject);
        //gizmo.SetProportionalScale(proportionalScale);
    }

    public void ToggleTransformGizmoProportionalScale()
    {
        proportionalScale = !proportionalScale;
        GameObject.FindGameObjectWithTag("SelectTransformGizmo").GetComponent<SelectTransformGizmo>().SetProportionalScale(proportionalScale);
        toggleProportionalScaleImage.color = proportionalScale ? Color.green : Color.red;
    }

    public void OnTransformChanged(TransformChangedEventArgs args)
    {
        //Debug.Log("OnTransformChanged: " + args.objectId + " id: " + id);
        //Debug.Log("interactive scale: " + transform.localScale + " child: " + args.childScale);
        if (args.objectId != id)
            return;

        //Debug.Log("4444444444444startScale: " + startScale + " transform.localScale: " + transform.localScale + " gameObject: " + childGameObject.transform.localScale);
        //Debug.Log(args.objectId);
        //Debug.Log(args.childScale);
        //Debug.Log(childGameObject);
        //Debug.Log(childGameObject.transform);
        //Debug.Log(childGameObject.transform.localScale);
        childGameObject.transform.localScale = args.childScale;
        //Debug.Log("5555555555555startScale: " + startScale + " transform.localScale: " + transform.localScale + " gameObject: " + childGameObject.transform.localScale);
        /*childGameObject.transform.localScale += new Vector3
        (
            (transform.localScale.x - startScale.x) * childGameObject.transform.localScale.x / startScale.x,
            (transform.localScale.y - startScale.y) * childGameObject.transform.localScale.y / startScale.y,
            (transform.localScale.z - startScale.z) * childGameObject.transform.localScale.z / startScale.z
        );*/

        /*boxCollider.size = new Vector3
        (
            boxCollider.size.x * transform.localScale.x / startScale.x,
            boxCollider.size.y * transform.localScale.y / startScale.y,
            boxCollider.size.z * transform.localScale.z / startScale.z
        );*/

        //transform.localScale = startScale;
    }

    Vector3 SetScale()
    {
        //Debug.Log("11111111startScale: " + startScale + " transform.localScale: " + transform.localScale + " gameObject: " + childGameObject.transform.localScale);
        //GameObject.FindGameObjectWithTag("SelectTransformGizmo").GetComponent<SelectTransformGizmo>().EnableRuntimeTransformGameObj(this.gameObject);
        var childScale = childGameObject.transform.localScale;
        childScale += new Vector3
        (
            (transform.localScale.x - startScale.x) * childGameObject.transform.localScale.x / startScale.x,
            (transform.localScale.y - startScale.y) * childGameObject.transform.localScale.y / startScale.y,
            (transform.localScale.z - startScale.z) * childGameObject.transform.localScale.z / startScale.z
        );
        //Debug.Log("22222222222startScale: " + startScale + " transform.localScale: " + transform.localScale + " gameObject: " + childGameObject.transform.localScale + " childScale: " + childScale);
        transform.localScale = startScale;
        //Debug.Log("333333333startScale: " + startScale + " transform.localScale: " + transform.localScale + " gameObject: " + childGameObject.transform.localScale + " childScale: " + childScale);
        return childScale;
    }

    public virtual void ToggleTransformGizmo()
    {
        isGizmoEnabled = !isGizmoEnabled;
        var childScale = SetScale();
        SetTransform(childScale);
    }
}
