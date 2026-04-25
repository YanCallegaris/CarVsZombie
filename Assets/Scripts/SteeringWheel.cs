using UnityEngine;

public class SteeringWheel : MonoBehaviour
{
    [SerializeField] private float maxSteeringAngle = 45f;
    [SerializeField] private float returnSpeed = 5f;

    private Quaternion initialRotation;

    private void Start()
    {
        initialRotation = transform.localRotation;
    }

    private void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");

        float targetAngle = horizontal * maxSteeringAngle;

        Quaternion targetRotation = initialRotation * Quaternion.Euler(0f, targetAngle, 0f);

        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            targetRotation,
            returnSpeed * Time.deltaTime
        );
    }
}