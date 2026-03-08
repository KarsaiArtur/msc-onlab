using System.IO;
using Dummiesman;
using UnityEngine;

public class Modelimport : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        string path = Path.Combine(Application.dataPath, "POC/Custom_object_import/monkeh.obj");
        LoadModel(path);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void LoadModel(string path)
    {
        OBJLoader loader = new OBJLoader();
        GameObject obj = loader.Load(path);
        obj.transform.position = Vector3.zero;
    }
}
