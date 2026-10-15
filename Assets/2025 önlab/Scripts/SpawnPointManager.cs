using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SpawnPointManager : MonoBehaviour
{
    /*static private SpawnPointManager instance;
    static public SpawnPointManager Instance
    {
        get
        {
            return instance;
        }
    }
    Vector3 mainCameraPos = Vector3.zero;
    Vector3 desiredPosition = Vector3.zero;

    void Start()
    {
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        instance = this;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    public void SetPositions(Vector3 mainCameraPos, Vector3Data desiredPosition)
    {
        this.mainCameraPos = mainCameraPos;
        this.desiredPosition = new Vector3(desiredPosition.x, desiredPosition.y, desiredPosition.z);
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        var xRRig = GameObject.FindGameObjectWithTag("XRRig");
        if (xRRig == null)
        {
            return;
        }
        var newPos = Vector3.zero - mainCameraPos + desiredPosition;
        xRRig.transform.position = new Vector3(newPos.x, 0, newPos.z);
    }*/
}
