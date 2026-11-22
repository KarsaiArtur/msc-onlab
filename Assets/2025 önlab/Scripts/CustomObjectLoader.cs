
using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityMeshSimplifier;

public class CustomObjectLoader
{
    private readonly CustomObjectPresenter customObjectPresenter;
    private readonly Material targetAreaMaterial;

    public CustomObjectLoader(CustomObjectPresenter customObjectPresenter, Material targetAreaMaterial = null)
    {
        this.customObjectPresenter = customObjectPresenter
            ?? throw new ArgumentNullException(nameof(customObjectPresenter));

        this.targetAreaMaterial = targetAreaMaterial;
    }

    public async Task<GameObject> CreateCustomObjectGameObject(
        string customObjectId,
        Vector3Data customObjectScale,
        bool isTargetArea)
    {
        byte[] glbData = await customObjectPresenter.LoadCustomObjectGlb(customObjectId);

        GameObject obj = await GlbLoaderHelper.LoadCustomObject(glbData);

        if (obj == null)
            throw new Exception($"Failed to load custom object: {customObjectId}");

        if (!isTargetArea)
        {
            obj.tag = "InteractiveObject";
        }
        else
        {
            obj.name = "TargetArea";
        }

        foreach (var renderer in obj.GetComponentsInChildren<MeshRenderer>())
        {
            var meshFilter = renderer.GetComponent<MeshFilter>();

            if (meshFilter == null || meshFilter.sharedMesh == null)
                continue;

            Mesh originalMesh = meshFilter.sharedMesh;

            var simplifier = new MeshSimplifier();
            simplifier.Initialize(originalMesh);
            simplifier.SimplifyMesh(0.07f);

            Mesh simplifiedMesh = simplifier.ToMesh();

            var collider = renderer.gameObject.AddComponent<MeshCollider>();
            collider.sharedMesh = simplifiedMesh;
            collider.convex = true;

            if (isTargetArea)
            {
                var materials = new Material[renderer.sharedMaterials.Length];

                for (int i = 0; i < materials.Length; i++)
                {
                    materials[i] = targetAreaMaterial;
                }

                renderer.materials = materials;
            }
        }

        SetScale(obj, customObjectScale);

        return obj;
    }

    private void SetScale(GameObject obj, Vector3Data newScale)
    {
        if (newScale == null)
            return;

        if (newScale.x == 0 && newScale.y == 0 && newScale.z == 0)
            return;

        obj.transform.localScale = new Vector3(
            newScale.x,
            newScale.y,
            newScale.z
        );
    }
}
