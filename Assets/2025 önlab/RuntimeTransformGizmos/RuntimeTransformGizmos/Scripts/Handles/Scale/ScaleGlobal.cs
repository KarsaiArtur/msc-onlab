using UnityEngine;

namespace RuntimeHandle
{
    /**
     * Created by Peter @sHTiF Stefcek 20.10.2020
     * Modified for OpenXR + Input System by GitHub Copilot
     */
    public class ScaleGlobal : HandleBase
    {
        private const float SIZE = 2;

        protected Vector3 _axis;
        protected Vector3 _startScale;
        private float _interactionDistance;
        private Ray _raxisRay;

        private Vector3 _startHitPoint;

        public ScaleGlobal Initialize(RuntimeTransformHandle p_parentTransformHandle, Vector3 p_axis, Color p_color)
        {
            _parentTransformHandle = p_parentTransformHandle;
            _axis = p_axis;
            _defaultColor = p_color;

            InitializeMaterial();

            transform.SetParent(p_parentTransformHandle.transform, false);

            GameObject o = new GameObject();
            o.transform.SetParent(transform, false);
            MeshRenderer mr = o.AddComponent<MeshRenderer>();
            mr.material = _material;
            MeshFilter mf = o.AddComponent<MeshFilter>();
            mf.mesh = MeshUtils.CreateBox(0.5f, 0.5f, 0.5f);
            MeshCollider mc = o.AddComponent<MeshCollider>();

            return this;
        }

        public override void Interact(Vector3 p_previousPosition)
        {
            Ray controllerRay = GetXRControllerRay();
            if (controllerRay.direction == Vector3.zero)
                controllerRay = Camera.main.ScreenPointToRay(new Vector2(Screen.width / 2, Screen.height / 2));

            float closestT = HandleMathUtils.ClosestPointOnRay(_raxisRay, controllerRay);
            Vector3 hitPoint = _raxisRay.GetPoint(closestT);

            float startDist = Vector3.Distance(_parentTransformHandle.target.position, _startHitPoint);
            float currDist = Vector3.Distance(_parentTransformHandle.target.position, hitPoint);

            float sensitivity = 0.2f;
            float axisScaleDelta = ((currDist - startDist) / startDist) * sensitivity;

            Vector3 snapping = _parentTransformHandle.scaleSnap;
            float snap = snapping.magnitude;
            if (snap != 0)
            {
                if (_parentTransformHandle.snappingType == HandleSnappingType.RELATIVE)
                {
                    axisScaleDelta = Mathf.Round(axisScaleDelta / snap) * snap;
                }
                else
                {
                    float axisStartScale = _startScale.magnitude;
                    axisScaleDelta = Mathf.Round((axisScaleDelta + axisStartScale) / snap) * snap - axisStartScale;
                }
            }

            delta = axisScaleDelta;
            Vector3 scale = _startScale * (1 + axisScaleDelta);

            scale.x = Mathf.Max(scale.x, 0.01f);
            scale.y = Mathf.Max(scale.y, 0.01f);
            scale.z = Mathf.Max(scale.z, 0.01f);

            _parentTransformHandle.target.localScale = scale;

            base.Interact(p_previousPosition);
        }

        public override void StartInteraction(Vector3 p_hitPoint)
        {
            base.StartInteraction(p_hitPoint);
            _startScale = _parentTransformHandle.target.localScale;

            Vector3 raxis = _parentTransformHandle.space == HandleSpace.LOCAL
                ? _parentTransformHandle.target.rotation * Vector3.one
                : Vector3.one;

            _raxisRay = new Ray(_parentTransformHandle.target.position, raxis.normalized);

            Ray controllerRay = GetXRControllerRay();
            if (controllerRay.direction == Vector3.zero)
                controllerRay = Camera.main.ScreenPointToRay(new Vector2(Screen.width / 2, Screen.height / 2));

            float closestT = HandleMathUtils.ClosestPointOnRay(_raxisRay, controllerRay);
            _startHitPoint = _raxisRay.GetPoint(closestT);
        }

        private Ray GetXRControllerRay()
        {
            if (_parentTransformHandle != null && _parentTransformHandle.rayOrigin != null)
            {
                return new Ray(_parentTransformHandle.rayOrigin.position, _parentTransformHandle.rayOrigin.forward);
            }
            return new Ray(Vector3.zero, Vector3.zero);
        }
    }
}