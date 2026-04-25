using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSwitch : MonoBehaviour
{
    public GameObject[] cameras;
    private bool changed;

    private void Update()
    {
        if (Input.GetKeyUp(KeyCode.C))
        {
            SwitchCamera();
        }
    }
    public void SwitchCamera()
    {
        changed = !changed;
        if (changed)
        {
            cameras[0].SetActive(false);
            cameras[1].SetActive(true);

        }
        else
        {
            cameras[0].SetActive(true);
            cameras[1].SetActive(false);
        }
    }
}
