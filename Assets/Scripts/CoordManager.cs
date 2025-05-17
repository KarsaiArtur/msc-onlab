
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static CoordManager;

public class CoordManager : TutorialTask
{
    TerrainType preferredTerrainType;
    void Start()
    {
        CreateCoords();
        Initialize();
        preferredTerrainType = (TerrainType)TutorialManager.instance.currentTutorialItemProperties["preferredTerrainType"];

        TerrainTypeMethods.terrainTypeSprites.AddRange(terrainTypeSprites);
    }

    public Vector3[] coords;
    public TerrainType[] coordTypes;
    int width = 12;
    int height = 12;

    private void CreateCoords()
    {
        coords = new Vector3[(height + 1) * (width + 1)];
        coordTypes = new TerrainType[(height + 1) * (width + 1)];

        for (int i = 0, z = 0; z <= height; z++)
        {
            for (int x = 0; x <= width; x++, i++)
            {
                coords[i] = new Vector3(x, 0, z);
                if(z == 0 || z == height || x == 0 || x == width){
                    coordTypes[i] = TerrainType.Grass;
                }
                else{
                    int r = Random.Range(0,5);
                    coordTypes[i] = TerrainType.Ice;
                }
            }
        }
    }
    public Vector3[] verts;
    public Color[] colors;
    public int[] tris;
    public Vector2[] uvs;
    public Vector2[] uvs2;
    public Vector2[] uvs3;
    public Vector2[] uvs4;

    void OnDrawGizmosSelected()
    {
        foreach (Vector3 vec3 in coords)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(vec3, .1f);
        }
    }
    public void Initialize()
    {
        var meshFilter = GetComponent<MeshFilter>();
        var mesh = new Mesh();
        meshFilter.mesh = mesh;

        verts = new Vector3[width * height * 6];
        colors = new Color[verts.Length];
        uvs = new Vector2[verts.Length];
        uvs2 = new Vector2[verts.Length];
        uvs3 = new Vector2[verts.Length];
        uvs4 = new Vector2[verts.Length];
        tris = new int[verts.Length];

        //pivot point inside of the coord array
        int origin = 0;

        for (int i = 0, z = 0; z < width; z++)
        {
            //outer loop for z-axis
            for (int x = 0; x < width; x++, i += 6)
            {
                //setting verts                    
                verts[i] = coords[origin + (x * (width + 1) + z)];
                verts[i + 1] = coords[origin + ((x + 1) * (width + 1) + z)];
                verts[i + 2] = coords[origin + ((x + 1) * (width + 1) + z + 1)];
                verts[i + 3] = coords[origin + (x * (width + 1) + z + 1)];

                colors[i] = VertexColor(coordTypes[origin + (x * (width + 1) + z)]);
                colors[i + 1] = VertexColor(coordTypes[origin + ((x + 1) * (width + 1) + z)]);
                colors[i + 2] = VertexColor(coordTypes[origin + ((x + 1) * (width + 1) + z + 1)]);
                colors[i + 3] = VertexColor(coordTypes[origin + (x * (width + 1) + z + 1)]);
                
                uvs2[i] = VertexColor2(coordTypes[origin + (x * (width + 1) + z)]);
                uvs2[i + 1] = VertexColor2(coordTypes[origin + ((x + 1) * (width + 1) + z)]);
                uvs2[i + 2] = VertexColor2(coordTypes[origin + ((x + 1) * (width + 1) + z + 1)]);
                uvs2[i + 3] = VertexColor2(coordTypes[origin + (x * (width + 1) + z + 1)]);

                uvs3[i] = VertexColor3(coordTypes[origin + (x * (width + 1) + z)]);
                uvs3[i + 1] = VertexColor3(coordTypes[origin + ((x + 1) * (width + 1) + z)]);
                uvs3[i + 2] = VertexColor3(coordTypes[origin + ((x + 1) * (width + 1) + z + 1)]);
                uvs3[i + 3] = VertexColor3(coordTypes[origin + (x * (width + 1) + z + 1)]);
                
                uvs4[i] = VertexColor4(coordTypes[origin + (x * (width + 1) + z)]);
                uvs4[i + 1] = VertexColor4(coordTypes[origin + ((x + 1) * (width + 1) + z)]);
                uvs4[i + 2] = VertexColor4(coordTypes[origin + ((x + 1) * (width + 1) + z + 1)]);
                uvs4[i + 3] = VertexColor4(coordTypes[origin + (x * (width + 1) + z + 1)]);

                
                //setting extra vertices
                verts[i + 4] = coords[origin + (x * (width + 1) + z + 1)];
                verts[i + 5] = coords[origin + ((x + 1) * (width + 1) + z)];

                //setting vertex colors
                colors[i + 4] = VertexColor(coordTypes[origin + (x * (width + 1) + z + 1)]);
                colors[i + 5] = VertexColor(coordTypes[origin + ((x + 1) * (width + 1) + z)]);
                /*colors[i + 4] = VertexColor(TerrainType.Grass);
                colors[i + 5] = VertexColor(TerrainType.Grass);*/
                uvs2[i + 4] = VertexColor2(coordTypes[origin + (x * (width + 1) + z + 1)]);
                uvs2[i + 5] = VertexColor2(coordTypes[origin + ((x + 1) * (width + 1) + z)]);

                uvs3[i + 4] = VertexColor3(coordTypes[origin + (x * (width + 1) + z + 1)]);
                uvs3[i + 5] = VertexColor3(coordTypes[origin + ((x + 1) * (width + 1) + z)]);

                uvs4[i + 4] = VertexColor4(coordTypes[origin + (x * (width + 1) + z + 1)]);
                uvs4[i + 5] = VertexColor4(coordTypes[origin + ((x + 1) * (width + 1) + z)]);

                //setting tris
                tris[i] = i;
                tris[i + 1] = i + 1;
                tris[i + 2] = i + 3;
                tris[i + 3] = i + 4;
                tris[i + 4] = i + 5;
                tris[i + 5] = i + 2;
                //setting uvs
                uvs[i] = new Vector2(0, 0);
                uvs[i + 1] = new Vector2(0, 1f);
                uvs[i + 2] = new Vector2(1f, 1f);
                uvs[i + 3] = new Vector2(1f, 0);
                uvs[i + 4] = new Vector2(1f, 0);
                uvs[i + 5] = new Vector2(0, 1f);
            }
        }
        mesh.vertices = verts;
        mesh.colors = colors;
        mesh.SetUVs(0, uvs);
        mesh.SetUVs(1, uvs2);
        mesh.SetUVs(2, uvs3);
        mesh.SetUVs(3, uvs4);
        mesh.SetColors(colors);
        mesh.triangles = tris;
        mesh.RecalculateNormals();
    }

    public Color VertexColor(TerrainType type)
    {
        if (type == TerrainType.Grass)
        {
            return new Color(1f, 0, 0, 0);
        }
        else if (type == TerrainType.Savannah)
        {
            return new Color(0, 1f, 0, 0);
        }
        else if (type == TerrainType.Snow)
        {
            return new Color(0, 0, 1f, 0);
        }
        else if (type == TerrainType.Forest)
        {
            return new Color(0, 0, 0, 1f);
        }
        else
        {
            return new Color(0, 0, 0, 0);
        }
    }

    public Vector2 VertexColor2(TerrainType type)
    {
        if (type == TerrainType.Sand)
        {
            return new Vector2(1f, 0);
        }
        else if (type == TerrainType.Dirt)
        {
            return new Vector2(0, 1f);
        }
        else
        {
            return new Vector2(0, 0);
        }
    }
    public Vector2 VertexColor3(TerrainType type)
    {
        if (type == TerrainType.Stone)
        {
            return new Vector2(1f, 0);
        }
        else if (type == TerrainType.Water)
        {
            return new Vector2(0, 1f);
        }
        else
        {
            return new Vector2(0, 0);
        }
    }

    public Vector2 VertexColor4(TerrainType type)
    {
        if (type == TerrainType.Rainforest)
        {
            return new Vector2(1f, 0);
        }
        else if (type == TerrainType.Ice)
        {
            return new Vector2(0, 1f);
        }
        else
        {
            return new Vector2(0, 0);
        }
    }

    public List<Vector3> GetGrid(Vector3 position)
    {
        var roundX = Mathf.Floor(position.x);
        var roundZ = Mathf.Floor(position.z);
        return new List<Vector3>{
            new Vector3(roundX, position.y, roundZ),
            new Vector3(roundX + 1, position.y, roundZ),
            new Vector3(roundX + 1, position.y, roundZ + 1),
            new Vector3(roundX, position.y, roundZ + 1),
        };
    }

    public void ChangeTerrainType(TerrainType terrainType, List<Vector3> inCoords)
    {
        for (var i = 0; i < coords.Length; i++)
        {
            for (var j = 0; j < inCoords.Count; j++)
            {
                if (Vector3sEqual(coords[i], inCoords[j]))
                {
                    coordTypes[i] = terrainType;
                    break;
                }
            }
        }
        Initialize();
        
        if (IsTutorialDone())
        {
            TaskCompleted();;
        }
    }

    bool IsTutorialDone()
    {
        int coordCount = coordTypes.Length - (width + height) * 2;
        int progression = 0;
        foreach (var coordType in coordTypes)
        {
            progression = progression + (coordType == preferredTerrainType ? 1 : 0);
        }
        return coordCount == progression;
    }

    bool Vector3sEqual(Vector3 a, Vector3 b){
        return Mathf.Approximately(a.x, b.x)
            && Mathf.Approximately(a.z, b.z);
    }


    public List<Sprite> terrainTypeSprites;
    public enum TerrainType
    {
        Grass,
        Forest,
        Savannah,
        Snow,
        Sand,
        Dirt,
        Water,
        Stone,
        Ice,
        Rainforest
    }
}
    static class TerrainTypeMethods
    {
        public static List<Sprite> terrainTypeSprites = new List<Sprite>();
        public static string GetName(this TerrainType s1)
        {
            switch (s1)
            {
                case TerrainType.Grass:
                    return "Grass";
                case TerrainType.Forest:
                    return "Forest";
                case TerrainType.Savannah:
                    return "Savannah";
                case TerrainType.Snow:
                    return "Snow";
                case TerrainType.Sand:
                    return "Sand";
                case TerrainType.Dirt:
                    return "Dirt";
                case TerrainType.Water:
                    return "Water";
                case TerrainType.Stone:
                    return "Stone";
                case TerrainType.Ice:
                    return "Ice";
                case TerrainType.Rainforest:
                    return "Rainforest";
                default:
                    return "";
            }
        }
        public static Sprite GetIcon(this TerrainType s1)
        {
            return terrainTypeSprites.Find(e => e.name.ToLower().Equals(s1.GetName().ToLower()));
        }
    }
