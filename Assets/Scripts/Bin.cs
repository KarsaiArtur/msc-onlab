using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bin : TutorialTask
{
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Dropping"))
        {
            progression++;
            RaiseChange();

            if (progression == goal)
            {
                TaskCompleted();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Dropping"))
        {
            progression--;
            RaiseChange();
        }
    }
}
