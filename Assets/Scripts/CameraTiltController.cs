using UnityEngine;

public class CameraTiltController : MonoBehaviour
{
    [Header("Camera Settings")]
    public Transform cameraTransform;  // Main Camera ka transform

    [Header("Tilt Settings")]
    public float tiltAngle = 5f;       // Kitna tilt hoga (5 degrees perfect hai)
    public float tiltSpeed = 8f;       // Kitni jaldi tilt hoga
    public float returnSpeed = 6f;     // Kitni jaldi normal position pe aayega

    [Header("Character References")]
    public PlayerController playerController;
    public ShadowController shadowController;

    [Header("Lane Settings")]
    public float laneDistance = 3f;    // Same as PlayerController

    [Header("Smooth Movement")]
    public bool enableSmoothPosition = true;
    public float positionSmoothSpeed = 10f;

    private int currentLane = 1;       // Current lane (0=left, 1=middle, 2=right)
    private int previousLane = 1;
    private float targetTiltZ = 0f;    // Target camera tilt
    private Vector3 originalRotation;  // Camera ka original rotation
    private Vector3 originalPosition;  // Camera ka original position

    void Start()
    {
        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
        }

        // Store original rotation
        originalRotation = cameraTransform.localEulerAngles;
        originalPosition = cameraTransform.localPosition;

        Debug.Log("Camera Tilt Controller initialized!");
    }

    void LateUpdate()
    {
        if (GameManager.Instance == null) return;
        if (GameManager.Instance.isGameOver || !GameManager.Instance.isGameStarted)
            return;

        // Get current active character's lane
        UpdateCurrentLane();

        // Check if lane changed
        if (currentLane != previousLane)
        {
            OnLaneChanged();
            previousLane = currentLane;
        }

        // Apply camera tilt
        ApplyCameraTilt();

        // Optional: Smooth camera X position
        if (enableSmoothPosition)
        {
            ApplyCameraPosition();
        }
    }

    void UpdateCurrentLane()
    {
        // Check which character is active
        if (playerController != null && playerController.isActiveCharacter)
        {
            currentLane = GetLaneFromPosition(playerController.transform.position.x);
        }
        else if (shadowController != null && shadowController.isActiveCharacter)
        {
            currentLane = GetLaneFromPosition(shadowController.transform.position.x);
        }
    }

    int GetLaneFromPosition(float xPosition)
    {
        // Convert X position to lane number
        // Left lane = -3, Middle = 0, Right = 3
        if (xPosition < -laneDistance / 2)
            return 0; // Left
        else if (xPosition > laneDistance / 2)
            return 2; // Right
        else
            return 1; // Middle
    }

    void OnLaneChanged()
    {
        // Calculate tilt based on direction
        if (currentLane > previousLane)
        {
            // Moving right → Tilt right
            targetTiltZ = -tiltAngle;
        }
        else if (currentLane < previousLane)
        {
            // Moving left → Tilt left
            targetTiltZ = tiltAngle;
        }

        Debug.Log("Lane changed: " + previousLane + " → " + currentLane + " | Tilt: " + targetTiltZ);
    }

    void ApplyCameraTilt()
    {
        // Get current rotation
        Vector3 currentRotation = cameraTransform.localEulerAngles;

        // Smoothly interpolate tilt
        float currentTiltZ = currentRotation.z;

        // Convert to -180 to 180 range
        if (currentTiltZ > 180)
            currentTiltZ -= 360;

        // Lerp to target tilt
        if (Mathf.Abs(targetTiltZ) > 0.1f)
        {
            // Tilting
            currentTiltZ = Mathf.Lerp(currentTiltZ, targetTiltZ, Time.deltaTime * tiltSpeed);
        }
        else
        {
            // Returning to normal
            currentTiltZ = Mathf.Lerp(currentTiltZ, 0f, Time.deltaTime * returnSpeed);
        }

        // Apply rotation
        cameraTransform.localEulerAngles = new Vector3(
            originalRotation.x,
            originalRotation.y,
            currentTiltZ
        );

        // Reset target tilt after applying (return to center)
        if (Mathf.Abs(currentTiltZ - targetTiltZ) < 0.5f)
        {
            targetTiltZ = 0f;
        }
    }

    void ApplyCameraPosition()
    {
        // Smoothly move camera X position to follow character
        float targetX = (currentLane - 1) * laneDistance * 0.2f; // Subtle X shift

        Vector3 targetPosition = new Vector3(
            originalPosition.x + targetX,
            originalPosition.y,
            originalPosition.z
        );

        cameraTransform.localPosition = Vector3.Lerp(
            cameraTransform.localPosition,
            targetPosition,
            Time.deltaTime * positionSmoothSpeed
        );
    }

    // Public methods for manual control
    public void ResetCamera()
    {
        targetTiltZ = 0f;
        currentLane = 1;
        previousLane = 1;
        cameraTransform.localEulerAngles = originalRotation;
        cameraTransform.localPosition = originalPosition;
    }
}