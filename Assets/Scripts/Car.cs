using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Car : MonoBehaviour
{
    PlayerController controller;
    public float speed;
    public float turnSpeed;

    private void Start()
    {
        controller = transform.parent.GetComponent<PlayerController>();
        controller.speed = speed;
        controller.turnSpeed = turnSpeed;
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Zombie")
        {
            collision.gameObject.GetComponent<Rigidbody>().isKinematic = false;
            collision.gameObject.GetComponent<Rigidbody>().AddForce(Vector3.up * 300);
            collision.gameObject.GetComponent<Animator>().enabled = false;
        }
    }
}
