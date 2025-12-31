using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // The player or object to follow
    public float smoothSpeed = 0.125f; // Smoothness factor
    public Vector3 offset; // Offset from the player

    void LateUpdate()
    {
        // Only follow on the x-axis (lock y and z positions)
        Vector3 desiredPosition = new Vector3(target.position.x + offset.x, transform.position.y, transform.position.z);
        // Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        Vector3 velocity = Vector3.zero; // Store velocity between frames
        Vector3 smoothedPosition = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothSpeed);

        transform.position = smoothedPosition;
    }
}
