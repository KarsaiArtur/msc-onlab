using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class AnimalFoodSocket : MonoBehaviour
{
    private XRSocketInteractor socket;
    [SerializeField] string tag;

    // Start is called before the first frame update
    void Start()
    {
        socket = GetComponent<XRSocketInteractor>();
    }

    // Update is called once per frame
    void Update()
    {
        if (socket.selectTarget != null && socket.selectTarget.CompareTag(tag))
        {
            Debug.Log("Jσσσσσσσσσσσσσσ");
        }
    }
}
