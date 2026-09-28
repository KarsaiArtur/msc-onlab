using Mirror;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TargetArea : InteractiveObject
{
    [SerializeField] protected Image toggleVisibleImage;
    Renderer _renderer;
    Collider _collider;
    Material _material;
    Color _colour;
    CollisionDetectMode _collisionDetectMode = CollisionDetectMode.COLLIDE;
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
    public TutorialPresenter tutorialPresenter
    {
        get
        {
            return AppInit.Instance.TutorialPresenter;
        }
    }
    public TutorialTaskPresenter TutorialTaskPresenter
    {
        get
        {
            return AppInit.Instance.TutorialTaskPresenter;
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
        //FOR GRABABLE TO WORK (BECAUSE OF COLLIDER ISTRIGGER)
        gameObject.SetActive(false);
        gameObject.SetActive(true);

        if (TutorialPlayModeManager.Instance.IsInTutorialPlayMode)
        {
            var targetAreaData = Presenter.GetTargetAreaById(id);
            _collisionDetectMode = targetAreaData.collisionDetectMode;

            gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
            var targetAreaChild = gameObject.transform.Find("TargetArea");

            if (targetAreaChild != null)
            {
                targetAreaChild.gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
            }
            SetStartingObjectsInside();
        }
    }

    public void SetPresenter()
    {
        Presenter.AddListenerOnDeleted(OnDeleted);
        Presenter.AddListenerOnSelectedChanged(OnSelectedChanged);
        Presenter.AddListenerOnLockedChanged(OnLockedChanged);
        Presenter.AddListenerOnVisibleChanged(OnVisibleChanged);
        Presenter.AddListenerOnTargetAreasToggled(OnToggleCollider);
        Presenter.AddListenerOnTransformChanged(OnTransformChanged);
        Presenter.AddListenerOnTargetAreasCleared(OnDeleted);
        Presenter.AddListenerOnActiveTargetAreasChanged(OnActiveTargetAreasChanged);
        TutorialTaskPresenter.AddListenerOnRemoved(OnTutorialTaskRemoved);
        tutorialPresenter.AddListenerOnTutorialSaveRequested(OnTutorialSaveRequested);
    }

    private void RemoveListeners()
    {
        if (Presenter == null) return;

        Presenter.RemoveListenerOnDeleted(OnDeleted);
        Presenter.RemoveListenerOnSelectedChanged(OnSelectedChanged);
        Presenter.RemoveListenerOnLockedChanged(OnLockedChanged);
        Presenter.RemoveListenerOnVisibleChanged(OnVisibleChanged);
        Presenter.RemoveListenerOnTargetAreasToggled(OnToggleCollider);
        Presenter.RemoveListenerOnTransformChanged(OnTransformChanged);
        Presenter.RemoveListenerOnTargetAreasCleared(OnDeleted);
        Presenter.RemoveListenerOnActiveTargetAreasChanged(OnActiveTargetAreasChanged);
        TutorialTaskPresenter.RemoveListenerOnRemoved(OnTutorialTaskRemoved);
        tutorialPresenter.RemoveListenerOnTutorialSaveRequested(OnTutorialSaveRequested);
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

    public void OnTutorialSaveRequested(TutorialSaveRequestedEventArgs args)
    {
        if (args.interactiveObject.isTargetArea && args.interactiveObject.id == id)
        {
            var childScale = childGameObject.transform.localScale;
            tutorialPresenter.SaveTutorial(new SaveInteractiveObjectChildScaleDto
            {
                id = id,
                isTargetArea = true,
                position = new Vector3Data(transform.position),
                rotation = new Vector3Data(transform.rotation.eulerAngles),
                childScale = new Vector3Data(CalculateChildScale(childScale)),
            });
        }
    }

    public override void SetTransform(Vector3 childScale)
    {
        TargetAreaNetworkSync.CmdSetTargetAreaTransform(id, transform.position, transform.rotation.eulerAngles, transform.localScale, childScale);
    }

    public override void DeleteObject()
    {
        base.DeleteObject();
        TargetAreaNetworkSync.CmdDeleteTargetArea(id);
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
        TargetAreaNetworkSync.CmdToggleTargetAreaLocked(id);
    }

    public void ToggleVisible()
    {
        TargetAreaNetworkSync.CmdToggleTargetAreaVisible(id);
    }

    public void OnVisibleChanged(VisibleChangedEventArgs args)
    {
        if (args.objectId == id)
        {
            toggleVisibleImage.color = args.isVisible ? Color.green : Color.red;
        }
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
            if (!SetComponentValues())
                return;
        }
        _colour.a = active ? 0.5f : 0f;
        _material.color = _colour;
        _collider.isTrigger = !active;
    }

    public void OnActiveTargetAreasChanged(ActiveTargetAreasChangedEventArgs args)
    {
        if (_material == null || _renderer == null || _collider == null)
        {
            if (!SetComponentValues())
                return;
        }

        if (args.targetAreaIds.Contains(id))
        {
            var targetAreaData = Presenter.GetTargetAreaById(id);
            _renderer.enabled = targetAreaData.isVisible;
            _colour.a = targetAreaData.isVisible ? 0.1f : 0f;
            _material.color = _colour;
        }
        else
        {
            _renderer.enabled = false;
            _colour.a = 0f;
            _material.color = _colour;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!isServer || _collisionDetectMode == CollisionDetectMode.FULLY_INSIDE || !TutorialPlayModeManager.Instance.IsInTutorialPlayMode)
            return;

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

    private void OnTriggerStay(Collider other)
    {
        if (!isServer || _collisionDetectMode == CollisionDetectMode.COLLIDE || !TutorialPlayModeManager.Instance.IsInTutorialPlayMode)
            return;

        if (Time.time < nextCheckTime.GetValueOrDefault(other, 0f))
            return;

        nextCheckTime[other] = Time.time + checkInterval;

        var tutorialObject = other.GetComponentInParent<TutorialObject>();

        if (!(other.tag == "PlayerCharacter" || (tutorialObject != null && tutorialObject.tag == "InteractiveObject")))
            return;

        var targetArea = Presenter.GetTargetAreaById(id);
        var tutorialObjectData = tutorialObjectPresenter.GetTutorialObjectById(tutorialObject?.id);

        if (tutorialObjectData != null && targetArea.tagName != tutorialObjectData.tagName)
            return;

        bool isFullyInside = IsColliderFullyInside(_collider, other);

        if (isFullyInside && !fullyInside.Contains(other))
        {
            fullyInside.Add(other);

            if (tutorialObject != null)
            {
                Presenter.ChangeObjectsInside(id, 1, tutorialObject.tag, tutorialObjectData);
            }
            else
            {
                Presenter.ChangeObjectsInside(id, 1, other.tag, null);
            }
        }
        else if (!isFullyInside && fullyInside.Contains(other))
        {
            fullyInside.Remove(other);

            if (tutorialObject != null)
            {
                Presenter.ChangeObjectsInside(id, -1, tutorialObject.tag, tutorialObjectData);
            }
            else
            {
                Presenter.ChangeObjectsInside(id, -1, other.tag, null);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!isServer || !TutorialPlayModeManager.Instance.IsInTutorialPlayMode)
            return;

        var tutorialObject = other.GetComponentInParent<TutorialObject>();

        if (_collisionDetectMode == CollisionDetectMode.COLLIDE)
        {
            if (tutorialObject != null)
            {
                Presenter.ChangeObjectsInside(id, -1, tutorialObject.tag, tutorialObjectPresenter.GetTutorialObjectById(tutorialObject.id));
            }
            else
            {
                Presenter.ChangeObjectsInside(id, -1, other.tag, tutorialObjectPresenter.GetTutorialObjectById(tutorialObject?.id));
            }
        }
        else
        {
            nextCheckTime.Remove(other);

            if (!fullyInside.Remove(other))
                return;

            if (tutorialObject != null)
            {
                Presenter.ChangeObjectsInside(id, -1, tutorialObject.tag, tutorialObjectPresenter.GetTutorialObjectById(tutorialObject.id));
            }
            else
            {
                Presenter.ChangeObjectsInside(id, -1, other.tag, null);
            }
        }
    }

    private readonly HashSet<Collider> fullyInside = new();
    private readonly Dictionary<Collider, float> nextCheckTime = new();
    [SerializeField] private float checkInterval = 0.3f;
    [SerializeField] private int minVertexSamples = 30;
    [SerializeField] private int maxVertexSamples = 600;
    [SerializeField, Range(0.1f, 1f)] private float insideThreshold = 0.85f;

    private bool IsColliderFullyInside(
        Collider outer,
        Collider inner,
        float tolerance = 0.001f)
    {
        if (inner is MeshCollider meshCollider &&
            meshCollider.sharedMesh != null)
        {
            var vertices = meshCollider.sharedMesh.vertices;
            int vertexCount = vertices.Length;

            if (vertexCount == 0)
                return false;

            int sampleCount = Mathf.Clamp(
                Mathf.CeilToInt(Mathf.Sqrt(vertexCount)),
                minVertexSamples,
                maxVertexSamples
            );

            sampleCount = Mathf.Min(sampleCount, vertexCount);

            int step = Mathf.Max(1, vertexCount / sampleCount);

            int checkedVertices = 0;
            int insideVertices = 0;

            float toleranceSqr = tolerance * tolerance;
            int requiredInside = Mathf.CeilToInt(sampleCount * insideThreshold);

            for (int i = 0; i < vertexCount; i += step)
            {
                checkedVertices++;

                Vector3 worldPoint =
                    meshCollider.transform.TransformPoint(vertices[i]);

                Vector3 closestPoint = outer.ClosestPoint(worldPoint);

                if ((closestPoint - worldPoint).sqrMagnitude <= toleranceSqr)
                {
                    insideVertices++;
                }

                int remainingVertices = sampleCount - checkedVertices;

                if (insideVertices + remainingVertices < requiredInside)
                    return false;
            }

            return insideVertices >= requiredInside;
        }

        Bounds bounds = inner.bounds;

        return
            IsPointInsideCollider(outer, bounds.min, tolerance) &&
            IsPointInsideCollider(outer, bounds.max, tolerance);
    }

    private bool IsPointInsideCollider(
        Collider collider,
        Vector3 point,
        float tolerance)
    {
        Vector3 closestPoint = collider.ClosestPoint(point);

        return (closestPoint - point).sqrMagnitude <= tolerance * tolerance;
    }

    public override void ToggleTransformGizmo()
    {
        base.ToggleTransformGizmo();
        Presenter.ToggleTransformGizmo(transform);
    }

    public bool SetComponentValues()
    {
        _renderer = GetComponentInChildren<Renderer>();
        _collider = GetComponentInChildren<Collider>();

        if (_renderer != null)
        {
            _material = _renderer.material;
            _colour = _material.color;
        }

        if (_renderer == null || _collider == null || _material == null)
        {
            return false;
        }

        return true;
    }

    public void InitPrefab(TargetAreaDto targetAreaDto)
    {

        if (targetAreaDto != null)
        {
            toggleLockImage.color = targetAreaDto.isLocked == true ? Color.green : Color.red;
            toggleVisibleImage.color = targetAreaDto.isVisible == true ? Color.green : Color.red;
        }

        SetComponentValues();
    }

    public override void InitCustom()
    {
        SetComponentValues();

        var isTargetAreaVisible = tutorialObjectPresenter.GetShowTargetAreas();
        ShowCollider(isTargetAreaVisible);

        if (TutorialPlayModeManager.Instance.IsInTutorialPlayMode)
        {
            var targetAreaData = Presenter.GetTargetAreaById(id);
            _collisionDetectMode = targetAreaData.collisionDetectMode;
            /*
            if (_renderer != null)
            {
                _renderer.enabled = false;
            }

            if (_colour != null)
            {
                _colour.a = 0f;
            }

            if (_material != null)
            {
                _material.color = _colour;
            }*/
            gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
            var targetAreaChild = gameObject.transform.Find("TargetArea");

            if (targetAreaChild != null)
            {
                targetAreaChild.gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
            }
            SetStartingObjectsInside();
        }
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
        if (!isServer)
            return;

        StartCoroutine(SetStartingObjectsInsideDelay());
    }

    public IEnumerator SetStartingObjectsInsideDelay()
    {
        yield return new WaitForFixedUpdate();
        TargetAreaNetworkSync.CmdSetStartingObjectsInside(id);
    }

    public override void OnStartClient()
    {
        base.OnStartClient();

        SetPresenter();
    }

    public void FromData(TargetAreaDto objData)
    {
        id = objData.id;
        rotationEuler = new Vector3(objData.rotation.x, objData.rotation.y, objData.rotation.z);
        transform.localScale = new Vector3(objData.scale.x, objData.scale.y, objData.scale.z);
        if (objData.childScale?.ToVector3() != Vector3.zero && childGameObject != null)
            childGameObject.transform.localScale = objData.childScale.ToVector3();
    }

    [ClientRpc]
    public async void RpcInitPrefab(TargetAreaDto targetAreaDto)
    {
        if (targetAreaDto != null)
        {
            toggleLockImage.color = targetAreaDto.isLocked == true ? Color.green : Color.red;
            toggleVisibleImage.color = targetAreaDto.isVisible == true ? Color.green : Color.red;
        }

        _renderer = GetComponentInChildren<Renderer>();
        _collider = GetComponentInChildren<Collider>();
        
        if (_renderer != null)
        {
            _material = _renderer.material;
            _colour = _material.color;
        }

        var isTargetAreaVisible = tutorialObjectPresenter.GetShowTargetAreas();
        ShowCollider(isTargetAreaVisible);

        childGameObject.transform.localScale = new Vector3(targetAreaDto.childScale.x, targetAreaDto.childScale.y, targetAreaDto.childScale.z);
    }
}
