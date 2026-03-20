using System;
using UnityEngine;

public class TargetArea : InteractiveObject
{
    private TargetAreaPresenter presenter;

    public void SetPresenter(TargetAreaPresenter presenter)
    {
        this.presenter = presenter;
        presenter.AddListenerOnDeleted(OnDeleted);
        presenter.AddListenerOnSelectedChanged(OnSelectedChanged);
        presenter.AddListenerOnLockedChanged(OnLockedChanged);

        presenter.AddTargetArea(ToData());
    }

    public override void Select()
    {
        base.Select();
        presenter.SelectTargetArea(id);
    }

    public override void Deselect()
    {
        base.Deselect();
        presenter.SelectTargetArea(null);
    }

    public override void DeleteObject()
    {
        base.DeleteObject();
        presenter.RemoveTargetArea(id);
    }

    public void ToggleLocked()
    {
        presenter.ToggleTargetAreaLocked();
    }

    public void OnDeleted(TargetAreaDeletedEventArgs args)
    {
        if (args.objectId == id) {
            RemoveListeners();
            
            Destroy(gameObject);
        }
    }

    private void RemoveListeners()
    {
        if (presenter == null) return;
        
        presenter.RemoveListenerOnDeleted(OnDeleted);
        presenter.RemoveListenerOnSelectedChanged(OnSelectedChanged);
        presenter.RemoveListenerOnLockedChanged(OnLockedChanged);
    }
    
    //********************************************************************************
    Renderer r;
    BoxCollider bc;
    Material mat;
    Color c;
    public int objectsInside = 0;
    public event EventHandler TargetNumberChanged;
    public int startingObjectsInside = 0;

    public void ResetTargetNumber()
    {
        TargetNumberChanged = null;
    }

    void Start()
    {
        base.Start();

        Init();

        if (TutorialPlayModeManager.Instance.isInPlayMode)
        {
            ShowCollider(false);
            r.enabled = false;
        }
    }

    protected override void Init()
    {
        base.Init();

        r = GetComponentInChildren<Renderer>();
        bc = GetComponent<BoxCollider>();
        mat = r.material;
        c = mat.color;
    }

    public void ShowCollider(bool active)
    {
        if (mat == null || r == null || bc == null)
        {
            Init();
        }

        c.a = active ? 0.5f : 0f;
        mat.color = c;

        bc.isTrigger = !active;

        //Deselect();
    }

    public override void OnGrab()
    {
        base.OnGrab();
        bc.isTrigger = true;
    }

    public override void OnRelease()
    {
        base.OnRelease();
        bc.isTrigger = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (TutorialPlayModeManager.Instance.isInPlayMode && TutorialPlayModeManager.Instance.GetTaskByID(taskID).detectMode == DetectMode.DETECT_OBJECTS && other.CompareTag("InteractiveObject"))
        {
            var tutorialObject = other.GetComponent<TutorialObject>();
            if (tutorialObject != null && tutorialObject.tagName != null && tagName != null && tutorialObject.tagName == tagName)
            {
                ObjectsInsideChanged(1);
            }
        }
        if (TutorialPlayModeManager.Instance.isInPlayMode && TutorialPlayModeManager.Instance.GetTaskByID(taskID).detectMode == DetectMode.DETECT_PLAYERS && other.CompareTag("MainCamera"))
        {
            ObjectsInsideChanged(1);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (TutorialPlayModeManager.Instance.isInPlayMode && TutorialPlayModeManager.Instance.GetTaskByID(taskID).detectMode == DetectMode.DETECT_OBJECTS && other.CompareTag("InteractiveObject"))
        {
            var tutorialObject = other.GetComponent<TutorialObject>();
            if (tutorialObject != null && tutorialObject.tagName != null && tagName != null && tutorialObject.tagName == tagName)
            {
                ObjectsInsideChanged(-1);
            }
        }
        if (TutorialPlayModeManager.Instance.isInPlayMode && TutorialPlayModeManager.Instance.GetTaskByID(taskID).detectMode == DetectMode.DETECT_PLAYERS && other.CompareTag("MainCamera"))
        {
            ObjectsInsideChanged(-1);
        }
    }

    void ObjectsInsideChanged(int number)
    {
        objectsInside += number;
        RaiseChange();
    }

    public void RaiseChange()
    {
        TargetNumberChanged?.Invoke(this, EventArgs.Empty);
    }

    public TargetAreaData ToData()
    {
        return new TargetAreaData
        (
            id,
            transform.position,
            transform.rotation.eulerAngles,
            transform.localScale,
            taskID,
            tagName,
            isLocked,
            false
        );
    }

    public void FromData(TargetAreaData objData)
    {
        id = objData.Id;
        rotationEuler = new Vector3(objData.rotation.x, objData.rotation.y, objData.rotation.z);
        transform.localScale = new Vector3(objData.scale.x, objData.scale.y, objData.scale.z);
        taskID = objData.taskID;
        tagName = objData.tagName;
        isLocked = objData.isLocked;
    }
}
