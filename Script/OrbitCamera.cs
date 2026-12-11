using UnityEngine;
using UnityEngine.UI; // needed for crosshair

public class OrbitCamera : MonoBehaviour
{
    [Header("Target Settings")]
    public Transform target;
    public Vector3 targetOffset = new Vector3(0, 1.5f, 0);

    [Header("Camera Settings")]
    public float normalDistance = 3.5f;
    public float aimDistance = 2.0f; // zoom when aiming
    public Vector3 normalOffset = new Vector3(0, 1.5f, 0); 
    public Vector3 aimOffset = new Vector3(0.5f, 1.6f, 0); // shift to shoulder
    public float zoomSpeed = 5f;
    public float mouseSensitivity = 3.0f;
    public float pitchMin = -15f;
    public float pitchMax = 60f;

    [Header("Collision Settings")]
    public float cameraRadius = 0.2f;
    public LayerMask collisionMask;

    [Header("UI Settings")]
    public Image crosshair; // drag your Crosshair UI here

    private float currentYaw = 0.0f;
    private float currentPitch = 0.0f;
    private float currentDistance;

    private Animator playerAnimator;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        currentDistance = normalDistance;

        if (target != null)
        {
            playerAnimator = target.GetComponent<Animator>();
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Mouse input
        currentYaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        currentPitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        currentPitch = Mathf.Clamp(currentPitch, pitchMin, pitchMax);

        Quaternion currentRotation = Quaternion.Euler(currentPitch, currentYaw, 0f);
        Vector3 focalPoint = target.position + targetOffset;
        Vector3 cameraDirection = currentRotation * -Vector3.forward;

        // Zoom logic
        bool isAiming = playerAnimator != null && playerAnimator.GetBool("isAiming");

        // choose offset + distance
        Vector3 targetOffsetNow = isAiming ? aimOffset : normalOffset;
        float targetDistance = isAiming ? aimDistance : normalDistance;

        // smooth transition
        targetOffset = Vector3.Lerp(targetOffset, targetOffsetNow, zoomSpeed * Time.deltaTime);
        currentDistance = Mathf.Lerp(currentDistance, targetDistance, zoomSpeed * Time.deltaTime);

        // Collision check
        float finalDistance = currentDistance;
        if (Physics.SphereCast(focalPoint, cameraRadius, cameraDirection, out RaycastHit hit, currentDistance, collisionMask))
        {
            finalDistance = hit.distance;
        }

        // Apply position & rotation
        transform.position = focalPoint + (cameraDirection * finalDistance);
        transform.rotation = currentRotation;

        // Crosshair toggle
        if (crosshair != null)
        {
            crosshair.enabled = isAiming;
        }
    }
}
