using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float laneDistance = 3f;
    public float laneChangeSpeed = 15f;
    private int currentLane = 1;
    private Vector3 targetPosition;

    [Header("Jump Settings")]
    public float jumpForce = 12f;
    public float gravity = -25f;
    private float verticalVelocity;
    private bool isGrounded = true;
    private bool isJumping = false;

    [Header("Slide Settings")]
    public float slideDuration = 0.6f;
    public float slideColliderHeight = 0.5f;
    private float originalColliderHeight;
    private bool isSliding = false;
    private float slideTimer = 0f;

    [Header("Components")]
    private CharacterController controller;
    private Animator animator;

    [Header("Control State")]
    public bool isActiveCharacter = true;

    [Header("Debug")]
    public bool showDebugLogs = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        if (controller)
        {
            originalColliderHeight = controller.height;
        }

        // Set initial target to current position
        targetPosition = transform.position;

        if (animator)
        {
            animator.SetBool("IsGrounded", true);
            animator.SetBool("IsJumping", false);
            animator.SetBool("IsSliding", false);
        }
    }

    void Update()
    {
        if (GameManager.Instance == null) return;
        if (GameManager.Instance.isGameOver || !GameManager.Instance.isGameStarted)
            return;

        if (isActiveCharacter)
        {
            HandleInput();
        }

        UpdateMovement();
        UpdateSlide();
        UpdateAnimations();
    }

    void HandleInput()
    {
        if (MobileInputManager.Instance != null)
        {
            // Lane switching
            if (MobileInputManager.Instance.GetLeftInput() && currentLane > 0)
            {
                currentLane--;
                UpdateTargetPosition();

                if (showDebugLogs)
                    Debug.Log("Player moving to lane " + currentLane);
            }
            else if (MobileInputManager.Instance.GetRightInput() && currentLane < 2)
            {
                currentLane++;
                UpdateTargetPosition();

                if (showDebugLogs)
                    Debug.Log("Player moving to lane " + currentLane);
            }

            // Jump
            if (MobileInputManager.Instance.GetJumpInput() && isGrounded && !isSliding)
            {
                Jump();
            }

            // Slide
            if (MobileInputManager.Instance.GetSlideInput() && isGrounded && !isSliding)
            {
                StartSlide();
            }
        }
    }

    void UpdateTargetPosition()
    {
        // Calculate X position based on lane
        float targetX = (currentLane - 1) * laneDistance;
        targetPosition = new Vector3(targetX, transform.position.y, transform.position.z);
    }

    void UpdateMovement()
    {
        // Get current position
        Vector3 currentPos = transform.position;

        // Smoothly move X towards target X
        float newX = Mathf.Lerp(currentPos.x, targetPosition.x, Time.deltaTime * laneChangeSpeed);

        // Handle vertical movement (gravity/jump)
        if (isGrounded)
        {
            if (verticalVelocity < 0)
            {
                verticalVelocity = -2f;
                isJumping = false;
            }
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        // Apply movement using CharacterController
        if (controller)
        {
            // Horizontal movement (difference from current X)
            float horizontalMove = newX - currentPos.x;

            // Create movement vector
            Vector3 move = new Vector3(horizontalMove, verticalVelocity * Time.deltaTime, 0);

            // Apply movement
            controller.Move(move);

            // Update grounded state
            isGrounded = controller.isGrounded;
        }
        else
        {
            // Fallback if no CharacterController (shouldn't happen)
            transform.position = new Vector3(newX, currentPos.y + verticalVelocity * Time.deltaTime, currentPos.z);
        }
    }

    void Jump()
    {
        verticalVelocity = jumpForce;
        isGrounded = false;
        isJumping = true;   // ADD THIS:
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayJumpSound();
        }
    }

    void StartSlide()
    {
        isSliding = true;
        slideTimer = slideDuration;

        if (controller)
        {
            controller.height = slideColliderHeight;
            controller.center = new Vector3(0, slideColliderHeight / 2, 0);
        }

        if (showDebugLogs)
            Debug.Log("Started slide for " + slideDuration + " seconds");

        // ADD THIS:
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySlideSound();
        }
    }

    void UpdateSlide()
    {
        if (isSliding)
        {
            slideTimer -= Time.deltaTime;

            if (slideTimer <= 0)
            {
                EndSlide();
            }
        }
    }

    void EndSlide()
    {
        isSliding = false;

        if (controller)
        {
            controller.height = originalColliderHeight;
            controller.center = new Vector3(0, originalColliderHeight / 2, 0);
        }

        if (showDebugLogs)
            Debug.Log("Slide ended");
    }

    void UpdateAnimations()
    {
        if (animator)
        {
            animator.SetBool("IsGrounded", isGrounded);
            animator.SetBool("IsJumping", isJumping);
            animator.SetBool("IsSliding", isSliding);
        }
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Obstacle"))
        {

            // ADD THIS:
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayObstacleHitSound();
            }
            if (GameManager.Instance != null)
                GameManager.Instance.GameOver();
        }
    }
}