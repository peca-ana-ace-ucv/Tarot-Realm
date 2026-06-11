using UnityEngine;

/// <summary>
/// Controls player movement, rotation, jumping, crouching, and sprinting.
/// </summary>
public class PlayerMovementController : MonoBehaviour
{
    public Transform cameraTransform;
    public float sprintSpeedMultiplier = 1.8f;
    public float speed = 5.0f;
    public float rotationSpeed = 120.0f;
    public float jumpForce = 7.0f;
    public float crouchSpeedMultiplier = 0.5f;

    private Rigidbody rb;
    private bool isCrouching = false;
    private bool isSprinting = false;

    private Vector3 originalScale;
    private Vector3 crouchScale;

    // Double jump system
    private bool doubleJumpUnlocked = false;
    private bool canDoubleJump = false;
    private bool isGrounded = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        originalScale = transform.localScale;
        crouchScale = new Vector3(originalScale.x, originalScale.y * 0.5f, originalScale.z);
    }

    private void Update()
    {
        GroundCheck();

        // Handle jump
        if (Input.GetButtonDown("Jump"))
        {
            if (isGrounded)
            {
                rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
                canDoubleJump = doubleJumpUnlocked; // allow double jump if unlocked
            }
            else if (canDoubleJump)
            {
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z); // reset Y
                rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
                canDoubleJump = false; // only one double jump allowed
            }
        }

        // Handle crouch
        if (Input.GetKeyDown(KeyCode.LeftControl))
            Crouch(true);
        else if (Input.GetKeyUp(KeyCode.LeftControl))
            Crouch(false);

        isSprinting = Input.GetKey(KeyCode.LeftShift);
    }

    private void FixedUpdate()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 camForward = cameraTransform.forward;
        camForward.y = 0f;
        camForward.Normalize();

        Vector3 camRight = cameraTransform.right;
        camRight.y = 0f;
        camRight.Normalize();

        Vector3 inputDirection = (camForward * vertical + camRight * horizontal).normalized;

        if (inputDirection.magnitude >= 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(inputDirection);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));
        }

        float currentSpeed = isCrouching ? speed * crouchSpeedMultiplier :
                              isSprinting ? speed * sprintSpeedMultiplier : speed;

        Vector3 moveDirection = inputDirection * currentSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + moveDirection);
    }

    private void Crouch(bool crouching)
    {
        isCrouching = crouching;
        transform.localScale = isCrouching ? crouchScale : originalScale;
    }

    private void GroundCheck()
    {
        isGrounded = Physics.Raycast(transform.position, Vector3.down, 1.1f);
    }

    /// <summary>
    /// Public method to unlock double jump.
    /// </summary>
    public void EnableDoubleJump()
    {
        doubleJumpUnlocked = true;
        Debug.Log("Double jump ability unlocked!");
    }
}
