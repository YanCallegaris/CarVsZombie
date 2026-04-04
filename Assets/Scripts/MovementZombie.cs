using UnityEngine;

public class MovementZombie : MonoBehaviour
{
    public Transform car;
    public float forwardSpeed = 3f;
    public float sideSpeed = 2f;
    public float turnSpeed = 5f;

    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        float side = 0f;

        if (car.position.x > rb.position.x + 0.2f)
            side = sideSpeed;
        else if (car.position.x < rb.position.x - 0.2f)
            side = -sideSpeed;

        Vector3 move = new Vector3(side, 0f, -forwardSpeed);

        rb.MovePosition(rb.position + move * Time.fixedDeltaTime);

        if (move != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move.normalized, Vector3.up);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, turnSpeed * Time.fixedDeltaTime));
        }
    }
}