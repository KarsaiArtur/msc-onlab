using Mirror;
using System;
using System.Collections;
using UnityEngine;

public class TargetArea : InteractiveObject
{
    Renderer _renderer;
    BoxCollider _collider;
    Material _material;
    Color _colour;
    public TargetAreaPresenter Presenter
    {
        get
        {
            return AppInit.Instance.TargetAreaPresenter;
        }
    }
    public TutorialObjectPresenter tutorialObjectPresenter
    {
        get
        {
            return AppInit.Instance.TutorialObjectPresenter;
        }
    }
    public TutorialTaskPresenter TutorialTaskPresenter
    {
        get
        {
            return AppInit.Instance.TutorialTaskPresenter;
        }
    }
    public TutorialObjectNetworkSync TutorialObjectNetworkSync
    {
        get
        {
            return TutorialObjectNetworkSync.Instance;
        }
    }
    public TargetAreaNetworkSync TargetAreaNetworkSync
    {
        get
        {
            return TargetAreaNetworkSync.Instance;
        }
    }

    void Start()
    {
        base.Start();

        Init();

        if (TutorialPlayModeManager.Instance.IsInTutorialPlayMode)
        {
            ShowCollider(false);
            _renderer.enabled = false;
            gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
            gameObject.transform.Find("Cube").gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
        }
    }

    public void SetPresenter()
    {
        Presenter.AddListenerOnDeleted(OnDeleted);
        Presenter.AddListenerOnSelectedChanged(OnSelectedChanged);
        Presenter.AddListenerOnLockedChanged(OnLockedChanged);
        Presenter.AddListenerOnTargetAreasToggled(OnToggleCollider);
        Presenter.AddListenerOnTransformChanged(OnTransformChanged);
        Presenter.AddListenerOnTargetAreasCleared(OnDeleted);
        TutorialTaskPresenter.AddListenerOnRemoved(OnTutorialTaskRemoved);
    }

    private void RemoveListeners()
    {
        if (Presenter == null) return;

        Presenter.RemoveListenerOnDeleted(OnDeleted);
        Presenter.RemoveListenerOnSelectedChanged(OnSelectedChanged);
        Presenter.RemoveListenerOnLockedChanged(OnLockedChanged);
        Presenter.RemoveListenerOnTargetAreasToggled(OnToggleCollider);
        Presenter.RemoveListenerOnTransformChanged(OnTransformChanged);
        Presenter.RemoveListenerOnTargetAreasCleared(OnDeleted);
        TutorialTaskPresenter.RemoveListenerOnRemoved(OnTutorialTaskRemoved);
    }

    public override void Select()
    {
        base.Select();
        Presenter.SelectTargetArea(id);
    }

    public override void Deselect()
    {
        base.Deselect();
        Presenter.SelectTargetArea(null);
    }

    public void OnTutorialTaskRemoved(TutorialTaskRemovedEventArgs args)
    {
        Presenter.RemoveTargetAreasByTaskId(args.taskId);
    }

    public override void SetTransform(Vector3 childScale)
    {
        //Presenter.SetTargetAreaTransform(id, transform.position, transform.rotation.eulerAngles, transform.localScale, childScale);
        TargetAreaNetworkSync.CmdSetTargetAreaTransform(id, transform.position, transform.rotation.eulerAngles, transform.localScale, childScale);
    }

    public override void DeleteObject()
    {
        base.DeleteObject();
        TargetAreaNetworkSync.CmdDeleteTargetArea(id);
        //Presenter.RemoveTargetArea(id);
    }

    public void OnDeleted(TargetAreaDeletedEventArgs args)
    {
        if (args.objectId != id && args.objectId != null)
            return;

        RemoveListeners();

        if (isServer)
        {
            NetworkServer.Destroy(gameObject);
        }
    }

    public void ToggleLocked()
    {
        //Presenter.ToggleTargetAreaLocked();
        TargetAreaNetworkSync.CmdToggleTargetAreaLocked(id);
    }

    public void OnToggleCollider(TargetAreaColliderChangedEventArgs args)
    {
        if (Presenter.GetTargetAreasByTaskId(args.taskId).Contains(id))
        {
            ShowCollider(args.ColliderEnabled);
        }
    }

    public void ShowCollider(bool active)
    {
        if (_material == null || _renderer == null || _collider == null)
        {
            Init();
        }
        _colour.a = active ? 0.5f : 0f;
        _material.color = _colour;
        _collider.isTrigger = !active;
    }
    
    void OnTriggerEnter(Collider other)
    {
        //var tutorialObject = other.GetComponent<TutorialObject>();
        var tutorialObject = other.GetComponentInParent<TutorialObject>();
        if (tutorialObject != null)
        {
            Presenter.ChangeObjectsInside(id, 1, tutorialObject.tag, tutorialObjectPresenter.GetTutorialObjectById(tutorialObject.id));
        }
        else
        {
            Presenter.ChangeObjectsInside(id, 1, other.tag, tutorialObjectPresenter.GetTutorialObjectById(tutorialObject?.id));
        }
    }

    private void OnTriggerExit(Collider other)
    {
        //var tutorialObject = other.GetComponent<TutorialObject>();
        var tutorialObject = other.GetComponentInParent<TutorialObject>();
        if (tutorialObject != null)
        {
            Presenter.ChangeObjectsInside(id, -1, tutorialObject.tag, tutorialObjectPresenter.GetTutorialObjectById(tutorialObject.id));
        }
        else
        {
            Presenter.ChangeObjectsInside(id, -1, other.tag, tutorialObjectPresenter.GetTutorialObjectById(tutorialObject?.id));
        }
    }

    public override void ToggleTransformGizmo()
    {
        base.ToggleTransformGizmo();
        Presenter.ToggleTransformGizmo(transform);
    }

    protected override void Init()
    {
        base.Init();
        var targetAreaData = Presenter.GetTargetAreaById(id);
        toggleLockImage.color = targetAreaData.isLocked == true ? Color.green : Color.red;

        _renderer = GetComponentInChildren<Renderer>();
        _collider = GetComponentInChildren<BoxCollider>();
        _material = _renderer.material;
        _colour = _material.color;
    }

    public override void OnGrab()
    {
        base.OnGrab();
        _collider.isTrigger = true;
    }

    public override void OnRelease()
    {
        base.OnRelease();
        _collider.isTrigger = false;
    }

    public void SetStartingObjectsInside()
    {
        StartCoroutine(SetStartingObjectsInsideDelay());
    }

    public IEnumerator SetStartingObjectsInsideDelay()
    {
        yield return new WaitForSeconds(1f);
        Presenter.SetStartingObjectsInside(id);
    }

    public override void OnStartClient()
    {
        base.OnStartClient();

        SetPresenter();
    }

    //********************************************************************************

    /*public void ResetTargetNumber()
    {
        TargetNumberChanged = null;
    }*/

    /*void OnTriggerEnter(Collider other)
    {
        if (TutorialPlayModeManager.Instance.isInPlayMode && TutorialPlayModeManager.Instance.GetTaskByID(taskId).detectMode == DetectMode.DETECT_OBJECTS && other.CompareTag("InteractiveObject"))
        {
            var tutorialObject = other.GetComponent<TutorialObject>();
            if (tutorialObject != null && tutorialObject.tagName != null && tagName != null && tutorialObject.tagName == tagName)
            {
                Presenter.ChangeObjectsInside(id, 1, other.tag, tutorialObject);
                //ObjectsInsideChanged(1);
            }
        }
        if (TutorialPlayModeManager.Instance.isInPlayMode && TutorialPlayModeManager.Instance.GetTaskByID(taskId).detectMode == DetectMode.DETECT_PLAYERS && other.CompareTag("MainCamera"))
        {
            Presenter.ChangeObjectsInside(id, 1);
            //ObjectsInsideChanged(1);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (TutorialPlayModeManager.Instance.isInPlayMode && TutorialPlayModeManager.Instance.GetTaskByID(taskId).detectMode == DetectMode.DETECT_OBJECTS && other.CompareTag("InteractiveObject"))
        {
            var tutorialObject = other.GetComponent<TutorialObject>();
            if (tutorialObject != null && tutorialObject.tagName != null && tagName != null && tutorialObject.tagName == tagName)
            {
                Presenter.ChangeObjectsInside(id, -1);
                //ObjectsInsideChanged(-1);
            }
        }
        if (TutorialPlayModeManager.Instance.isInPlayMode && TutorialPlayModeManager.Instance.GetTaskByID(taskId).detectMode == DetectMode.DETECT_PLAYERS && other.CompareTag("MainCamera"))
        {
            Presenter.ChangeObjectsInside(id, -1);
            //ObjectsInsideChanged(-1);
        }
    }*/

    /*void ObjectsInsideChanged(int number)
    {
        objectsInside += number;
        RaiseChange();
    }

    public void RaiseChange()
    {
        TargetNumberChanged?.Invoke(this, EventArgs.Empty);
    }*/

    public void FromData(TargetAreaDto objData)
    {
        id = objData.id;
        rotationEuler = new Vector3(objData.rotation.x, objData.rotation.y, objData.rotation.z);
        transform.localScale = new Vector3(objData.scale.x, objData.scale.y, objData.scale.z);
        if (objData.childScale.ToVector3() != Vector3.zero)
            childGameObject.transform.localScale = objData.childScale.ToVector3();
    }
}
