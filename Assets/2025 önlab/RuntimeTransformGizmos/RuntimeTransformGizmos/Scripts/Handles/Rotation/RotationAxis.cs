using System;
using UnityEngine;

namespace RuntimeHandle
{
    /**
     * Created by Peter @sHTiF Stefcek 20.10.2020
     * Modified for OpenXR + Input System by GitHub Copilot
     */
    public class RotationAxis : HandleBase
    {
        private Mesh _arcMesh;
        private Material _arcMaterial;
        private Vector3 _axis;
        private Vector3 _rotatedAxis;
        private Plane _axisPlane;
        private Vector3 _tangent;
        private Vector3 _biTangent;

        private Quaternion _startRotation;

        public RotationAxis Initialize(RuntimeTransformHandle p_runtimeHandle, Vector3 p_axis, Color p_color)
        {
            _parentTransformHandle = p_runtimeHandle;
            _axis = p_axis;
            _defaultColor = p_color;

            InitializeMaterial();

            transform.SetParent(p_runtimeHandle.transform, false);

            GameObject o = new GameObject();
            o.transform.SetParent(transform, false);
            MeshRenderer mr = o.AddComponent<MeshRenderer>();
            mr.material = _material;
            MeshFilter mf = o.AddComponent<MeshFilter>();
            mf.mesh = MeshUtils.CreateTorus(2f, .05f, 32, 6);
            MeshCollider mc = o.AddComponent<MeshCollider>();
            mc.sharedMesh = MeshUtils.CreateTorus(2f, .2f, 32, 6);
            o.transform.localRotation = Quaternion.FromToRotation(Vector3.up, _axis);
            return this;
        }

        public override void Interact(Vector3 p_previousPosition)
        {
            Ray controllerRay = GetXRControllerRay();
            if (controllerRay.direction == Vector3.zero)
                controllerRay = Camera.main.ScreenPointToRay(new Vector2(Screen.width / 2, Screen.height / 2));

            if (!_axisPlane.Raycast(controllerRay, out float hitT))
            {
                base.Interact(p_previousPosition);
                return;
            }

            Vector3 hitPoint = controllerRay.GetPoint(hitT);
            Vector3 hitDirection = (hitPoint - _parentTransformHandle.target.position).normalized;
            float x = Vector3.Dot(hitDirection, _tangent);
            float y = Vector3.Dot(hitDirection, _biTangent);
            float angleRadians = Mathf.Atan2(y, x);
            float angleDegrees = angleRadians * Mathf.Rad2Deg;

            if (_parentTransformHandle.rotationSnap != 0)
            {
                angleDegrees = Mathf.Round(angleDegrees / _parentTransformHandle.rotationSnap) * _parentTransformHandle.rotationSnap;
                angleRadians = angleDegrees * Mathf.Deg2Rad;
            }

            if (_parentTransformHandle.space == HandleSpace.LOCAL)
            {
                _parentTransformHandle.target.localRotation = _startRotation * Quaternion.AngleAxis(angleDegrees, _axis);
            }
            else
            {
                Vector3 invertedRotatedAxis = Quaternion.Inverse(_startRotation) * _axis;
                _parentTransformHandle.target.rotation = _startRotation * Quaternion.AngleAxis(angleDegrees, invertedRotatedAxis);
            }

            _arcMesh = MeshUtils.CreateArc(transform.position, hitPoint, _rotatedAxis, 2, angleRadians, Mathf.Abs(Mathf.CeilToInt(angleDegrees)) + 1);
            //DrawArc();

            base.Interact(p_previousPosition);
        }

        public override void StartInteraction(Vector3 p_hitPoint)
        {
            base.StartInteraction(p_hitPoint);

            _startRotation = _parentTransformHandle.space == HandleSpace.LOCAL ? _parentTransformHandle.target.localRotation : _parentTransformHandle.target.rotation;

            _arcMaterial = new Material(Shader.Find("sHTiF/HandleShader"));
            _arcMaterial.color = new Color(1, 1, 0, .4f);
            _arcMaterial.renderQueue = 5000;

            if (_parentTransformHandle.space == HandleSpace.LOCAL)
            {
                _rotatedAxis = _startRotation * _axis;
            }
            else
            {
                _rotatedAxis = _axis;
            }

            _axisPlane = new Plane(_rotatedAxis, _parentTransformHandle.target.position);

            Vector3 startHitPoint;
            Ray controllerRay = GetXRControllerRay();
            if (controllerRay.direction == Vector3.zero)
                controllerRay = Camera.main.ScreenPointToRay(new Vector2(Screen.width / 2, Screen.height / 2));

            if (_axisPlane.Raycast(controllerRay, out float hitT))
            {
                startHitPoint = controllerRay.GetPoint(hitT);
            }
            else
            {
                startHitPoint = _axisPlane.ClosestPointOnPlane(p_hitPoint);
            }

            _tangent = (startHitPoint - _parentTransformHandle.target.position).normalized;
            _biTangent = Vector3.Cross(_rotatedAxis, _tangent);
        }

        public override void EndInteraction()
        {
            base.EndInteraction();
            delta = 0;
        }

        void DrawArc()
        {
            Graphics.DrawMesh(_arcMesh, Matrix4x4.identity, _arcMaterial, 0);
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