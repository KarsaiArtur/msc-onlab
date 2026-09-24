using Mirror;
using UnityEngine;
using UnityEngine.UI;

public abstract class InteractiveObject : NetworkBehaviour
{
    public void OnSelectedChanged(SelectedChangedEventArgs args)
    {
        if (isGizmoEnabled)
        {
            isGizmoEnabled = false;
            var childScale = childGameObject.transform.localScale;
            childScale = CalculateChildScale(childScale);
            transform.localScale = startScale;
            SetTransform(childScale);
        }
        var isObjectSelected = args.objectId == id;
        ui.SetActive(isObjectSelected);

        if (isObjectSelected || args.objectId == null)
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
    [SerializeField] protected GameObject ui;
    public bool proportionalScale = false;
    [SerializeField] Image toggleProportionalScaleImage;
    public float uiYPosition = 0.35f;
    public ObjectGrabInteractable grabInteractable;
    [SerializeField] protected Image toggleLockImage;
    protected Vector3 rotationEuler = Vector3.zero;
    [SerializeField] public GameObject childGameObject;
    Vector3 startScale;
    bool isGizmoEnabled = false;

    protected void Start()
    {
        Init();

        grabInteractable.yRotation = rotationEuler.y;
        transform.rotation = Quaternion.Euler(rotationEuler.x, rotationEuler.y, rotationEuler.z);

        startScale = transform.localScale;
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
        grabInteractable = GetComponent<ObjectGrabInteractable>();
    }

    public virtual void InitCustom()
    {
        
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

    public virtual void SetTransform(Vector3 childScale) {}

    public void ToggleTransformGizmoProportionalScale()
    {
        proportionalScale = !proportionalScale;
        GameObject.FindGameObjectWithTag("SelectTransformGizmo").GetComponent<SelectTransformGizmo>().SetProportionalScale(proportionalScale);
        toggleProportionalScaleImage.color = proportionalScale ? Color.green : Color.red;
    }

    public void OnTransformChanged(TransformChangedEventArgs args)
    {
        if (args.objectId != id)
            return;

        childGameObject.transform.localScale = args.childScale;
    }

    protected Vector3 CalculateChildScale(Vector3 childScale)
    {
        childScale += new Vector3
        (
            (transform.localScale.x - startScale.x) * childGameObject.transform.localScale.x / startScale.x,
            (transform.localScale.y - startScale.y) * childGameObject.transform.localScale.y / startScale.y,
            (transform.localScale.z - startScale.z) * childGameObject.transform.localScale.z / startScale.z
        );

        return childScale;
    }

    public virtual void ToggleTransformGizmo()
    {
        isGizmoEnabled = !isGizmoEnabled;
        var childScale = childGameObject.transform.localScale;
        childScale = CalculateChildScale(childScale);
        transform.localScale = startScale;
        
        SetTransform(childScale);
    }
}
