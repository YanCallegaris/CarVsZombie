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
            collision.gameObject.GetComponent<Rigidbody>().AddForce(Vector3.up * 50);
            StartCoroutine(AnimationZombie(collision.gameObject));
        }
    }

    IEnumerator AnimationZombie(GameObject zombie)
    {
        yield return new WaitForSeconds(.05f);
        zombie.GetComponent<Animator>().SetTrigger("CarHit");
        yield return new WaitForSeconds(1f);
        zombie.GetComponent<Animator>().enabled = false;
    }
}
