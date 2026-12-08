using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 6f;
    public float runSpeed = 10f;
    public float rotationSpeed = 10f;
    public float jumpForce = 7f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.3f;
    public LayerMask groundMask;

    [Header("References")]
    public Transform cameraTransform;

    private Rigidbody rb;
    private Vector3 moveDirection;
    private bool isGrounded;
    private bool jumpRequested;
    private float currentSpeed;
    private Vector3 respawnPoint;
    private Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        respawnPoint = transform.position;
        anim = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        // 1. Check if player is touching the ground
        isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundMask);

        // 2. Read keyboard input (WASD or Arrow Keys)
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        // 3. Calculate movement direction relative to the camera
        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        moveDirection = (camForward * vertical + camRight * horizontal).normalized;

        // 4. Switch between Walk and Run (Left Shift)
        currentSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : moveSpeed;

        // 5. Capture Jump input in Update so we never miss a button press
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            jumpRequested = true;
        }

        if (anim != null)
        {
            bool isMoving = Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.1f || Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.1f;
            bool isRunning = isMoving && Input.GetKey(KeyCode.LeftShift);

            anim.SetBool("IsMoving", isMoving);
            anim.SetBool("IsRunning", isRunning);
            anim.SetBool("IsGrounded", isGrounded);
        }

    }

    void FixedUpdate()
    {
        // Apply horizontal velocity while keeping gravity velocity on Y
        Vector3 targetVelocity = moveDirection * currentSpeed;
        rb.linearVelocity = new Vector3(targetVelocity.x, rb.linearVelocity.y, targetVelocity.z);

        // Rotate player smoothly towards movement direction
        if (moveDirection.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
        }

        // Apply Jump impulse
        if (jumpRequested)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpRequested = false;
        }
    }

    public void SetCheckpoint(Vector3 newPosition){
        respawnPoint = newPosition;
    }

    public void Respawn(){
    transform.SetParent(null); // Detach if player was on a moving platform
    rb.linearVelocity = Vector3.zero;
    rb.angularVelocity = Vector3.zero;
    transform.position = respawnPoint;
    }
    
}