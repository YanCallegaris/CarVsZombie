using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Car : MonoBehaviour
{
    PlayerController controller;
    Rigidbody carRb;
    public float speed;
    public float turnSpeed;

    private void Start()
    {
        controller = transform.parent.GetComponent<PlayerController>();
        controller.speed = speed;
        controller.turnSpeed = turnSpeed;

        carRb = GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Zombie")
        {
            collision.gameObject.GetComponent<Rigidbody>().isKinematic = false;
            collision.gameObject.GetComponent<Rigidbody>().AddForce(Vector3.up * 50);
            StartCoroutine(AnimationZombie(collision.gameObject));
            StartCoroutine(CorrectCarAfterImpact());
        }
    }

    IEnumerator AnimationZombie(GameObject zombie)
    {
        yield return new WaitForSeconds(.05f);
        zombie.GetComponent<Animator>().SetTrigger("CarHit");
        yield return new WaitForSeconds(1f);
        zombie.GetComponent<Animator>().enabled = false;
    }

    IEnumerator CorrectCarAfterImpact()
    {
        yield return new WaitForFixedUpdate();

        Vector3 localVelocity = transform.parent.InverseTransformDirection(carRb.velocity);

        localVelocity.x *= 0.1f; // reduz o deslize lateral
        carRb.velocity = transform.TransformDirection(localVelocity);

        carRb.angularVelocity = Vector3.zero; // para de rodar/tombar

        Vector3 euler = transform.eulerAngles;
        carRb.MoveRotation(Quaternion.Euler(0f, euler.y, 0f)); // mantém só o Y
    }
}