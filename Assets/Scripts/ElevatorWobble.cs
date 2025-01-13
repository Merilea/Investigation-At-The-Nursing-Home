using UnityEngine;

public class ElevatorWobble : MonoBehaviour
{
    public float wobbleAmount = 0.1f; // The amount of wobble on the X-axis
    public float wobbleSpeed = 2f;    // The speed of the wobble

    private Vector3 initialPosition;

    void Start()
    {
        // Store the elevator's initial position
        initialPosition = transform.position;
    }

    void Update()
    {
        // Calculate the wobble on the X-axis
        float wobbleX = Mathf.Sin(Time.time * wobbleSpeed) * wobbleAmount;

        // Apply the wobble only on the X-axis, while keeping Y and Z fixed
        transform.position = new Vector3(initialPosition.x + wobbleX, initialPosition.y, initialPosition.z);
    }
}
