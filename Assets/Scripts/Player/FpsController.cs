using UnityEngine;

public class FpsController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 10f;
    [SerializeField] float cameraSensitivity = 5f;
    [SerializeField] float clampRotation = 80f;
    [SerializeField] Transform cam = null;
    [SerializeField] Transform groundCheckPos = null;
    [SerializeField] LayerMask groundLayer = new LayerMask();
    [SerializeField] Transform headPos = default;

    [Header("Jump Settings")]
    [SerializeField] float jumpForce = 5f;
    [Space(20)]
    FpsControllerInput fpsControllerInput;
    Rigidbody rb;
    float mouseX;
    float mouseY;
    public bool isGrounded;
    [Range(.001f, 1f)]
    [SerializeField] float groundCheckRadius = .1f;

    FpsAnimationController animationController;
    bool jump;

    private float _initialYRotation;

    public bool lockControls;


    private void Awake()
    {
        fpsControllerInput = GetComponent<FpsControllerInput>();
        animationController = GetComponent<FpsAnimationController>();
        rb = GetComponent<Rigidbody>();

        // Lock the cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Start()
    {
        _initialYRotation = transform.localRotation.eulerAngles.y;
    }

    private void Update()
    {
        if (lockControls)
            return;

        LookAround();
        if (fpsControllerInput.Jump() && IsGrounded())
        {
            jump = true;
        }
    }

    private void FixedUpdate()
    {
        isGrounded = IsGrounded(); // Here isGrounded stores the value from the method IsGrounded()

        if (lockControls)
            return;

        Movement();
        Jump();
    }

    private void Movement()
    {
        Vector2 moveAxis = fpsControllerInput.GetMoveAxis();

        if (moveAxis.magnitude > 0.1f) // Added small threshold to prevent tiny inputs from affecting movement
        {
            Vector3 moveDirection = transform.forward * moveAxis.y + transform.right * moveAxis.x;
            rb.velocity = moveDirection * moveSpeed + Vector3.up * rb.velocity.y;
        }
        else
        {
            rb.velocity = Vector3.up * rb.velocity.y; // Only keep the y velocity for gravity effect
        }

        animationController.PlayerAnimation(moveAxis);
    }

    void LookAround()
    {
        cam.position = headPos.position;

        // Smooth camera rotation with clamping
        mouseX += fpsControllerInput.GetMouseAxis().x * cameraSensitivity;
        mouseY -= fpsControllerInput.GetMouseAxis().y * cameraSensitivity;

        // Clamp the vertical rotation to avoid flipping
        mouseY = Mathf.Clamp(mouseY, -clampRotation, clampRotation);

        cam.localRotation = Quaternion.Euler(mouseY, 0, 0);
        transform.localRotation = Quaternion.Euler(0, _initialYRotation + mouseX, 0);
    }

    void Jump()
    {
        if (jump)
        {
            ApplyJump();
        }
    }

    void ApplyJump()
    {
        rb.AddForce(transform.up * jumpForce * 100f, ForceMode.Impulse);
        jump = false;
    }

    bool IsGrounded() // This is the method for checking if the player is grounded
    {
        return Physics.CheckSphere(groundCheckPos.position, groundCheckRadius, groundLayer);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(groundCheckPos.position, groundCheckRadius);
    }
}
