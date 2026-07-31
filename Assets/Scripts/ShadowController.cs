using UnityEngine;

public class ShadowController : MonoBehaviour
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
    
    [Header("Ground Check")]
    public float groundCheckDistance = 0.2f; // Distance to check for ground
    public LayerMask groundLayer; // What is considered ground
    
    [Header("Slide Settings")]
    public float slideDuration = 0.6f;
    public float slideColliderHeight = 0.5f;
    private float originalColliderHeight;
    private bool isSliding = false;
    private float slideTimer = 0f;
    
    [Header("Shadow Abilities")]
    public bool canPassThroughObstacles = true;
    public bool canActivateSwitches = true;
    
    [Header("Components")]
    private CapsuleCollider capsuleCollider;
    private Rigidbody rb;
    private Animator animator;
    
    [Header("Control State")]
    public bool isActiveCharacter = false;
    
    [Header("Visual Feedback")]
    public GameObject glowEffect;
    
    void Start()
    {
        capsuleCollider = GetComponent<CapsuleCollider>();
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        
        if (capsuleCollider)
        {
            originalColliderHeight = capsuleCollider.height;
        }
        
        targetPosition = transform.position;
        
        // Make sure rigidbody is set correctly
        if (rb)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
        
        // Set initial animation state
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
            
            if (glowEffect)
                glowEffect.SetActive(true);
        }
        else
        {
            if (glowEffect)
                glowEffect.SetActive(false);
        }
        
        CheckGround(); // IMPORTANT: Check if on ground
        UpdateMovement();
        UpdateSlide();
        UpdateAnimations();
    }
    
    // NEW: Better ground check using Raycast
    void CheckGround()
    {
        // Cast a ray downward from character
        Vector3 rayStart = transform.position + Vector3.up * 0.1f;
        
        if (Physics.Raycast(rayStart, Vector3.down, groundCheckDistance + 0.1f))
        {
            if (!isGrounded && verticalVelocity < 0)
            {
                // Just landed
                isGrounded = true;
                isJumping = false;
                verticalVelocity = 0f;
            }
            else
            {
                isGrounded = true;
            }
        }
        else
        {
            isGrounded = false;
        }
        
        // Debug: Draw the raycast line in Scene view
        Debug.DrawRay(rayStart, Vector3.down * (groundCheckDistance + 0.1f), 
            isGrounded ? Color.green : Color.red);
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
            }
            else if (MobileInputManager.Instance.GetRightInput() && currentLane < 2)
            {
                currentLane++;
                UpdateTargetPosition();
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
        targetPosition = new Vector3((currentLane - 1) * laneDistance, transform.position.y, transform.position.z);
    }
    
    void UpdateMovement()
    {
        Vector3 currentPos = transform.position;
        
        // Smooth lane switching
        currentPos.x = Mathf.Lerp(currentPos.x, targetPosition.x, Time.deltaTime * laneChangeSpeed);
        
        // Apply gravity when not grounded
        if (!isGrounded)
        {
            verticalVelocity += gravity * Time.deltaTime;
        }
        else
        {
            if (verticalVelocity < 0)
            {
                verticalVelocity = 0f;
            }
        }
        
        // Apply vertical movement
        currentPos.y += verticalVelocity * Time.deltaTime;
        
        // Clamp to ground (don't go below y = 0)
        if (currentPos.y < 0f)
        {
            currentPos.y = 0f;
            isGrounded = true;
            isJumping = false;
            verticalVelocity = 0f;
        }
        
        transform.position = currentPos;
    }
    
    void Jump()
    {
        verticalVelocity = jumpForce;
        isGrounded = false;
        isJumping = true;
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayJumpSound();
        }
    }
    
    void StartSlide()
    {
        isSliding = true;
        slideTimer = slideDuration;
        
        if (capsuleCollider)
        {
            capsuleCollider.height = slideColliderHeight;
            capsuleCollider.center = new Vector3(0, slideColliderHeight / 2, 0);
        }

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
        
        if (capsuleCollider)
        {
            capsuleCollider.height = originalColliderHeight;
            capsuleCollider.center = new Vector3(0, originalColliderHeight / 2, 0);
        }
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
    
    void OnTriggerEnter(Collider other)
    {
        // Shadow can activate switches
        if (other.CompareTag("Switch") && canActivateSwitches)
        {
            SwitchObstacle switchObj = other.GetComponent<SwitchObstacle>();
            if (switchObj != null)
            {
                switchObj.Activate();
            }
        }
        
        // Shadow fails on shadow-specific obstacles
        if (other.CompareTag("ShadowObstacle"))
        {
            if (GameManager.Instance != null)
                GameManager.Instance.GameOver();
        }
        
        // Collect coins
        if (other.CompareTag("Coin"))
        {
            // Coin script will handle collection
        }
    }
}