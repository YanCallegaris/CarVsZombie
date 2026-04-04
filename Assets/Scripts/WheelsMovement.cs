using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WheelsMovement : MonoBehaviour
{
    public float rotationVelocity;

    private void FixedUpdate()
    {
        gameObject.transform.Rotate(Vector3.right * rotationVelocity * Time.deltaTime);
    }
}
