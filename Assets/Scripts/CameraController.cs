using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Target")]
    public Transform target; // The Player

    [Header("Camera Settings")]
    public float distance = 6f;
    public float heightOffset = 1.5f;
    public float mouseSensitivity = 3f;
    public float minVerticalAngle = -5f;
    public float maxVerticalAngle = 55f;

    private float yaw = 0f;    // Left / Right rotation
    private float pitch = 20f; // Up / Down rotation

    void Start()
    {
        // Lock and hide the mouse cursor during gameplay
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (target == null || Time.timeScale == 0f) return;

        // Read mouse movement
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minVerticalAngle, maxVerticalAngle);

        // Calculate camera position behind the player
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 lookTarget = target.position + Vector3.up * heightOffset;
        Vector3 desiredPosition = lookTarget + rotation * new Vector3(0f, 0f, -distance);

        transform.position = desiredPosition;
        transform.LookAt(lookTarget);
    }
}