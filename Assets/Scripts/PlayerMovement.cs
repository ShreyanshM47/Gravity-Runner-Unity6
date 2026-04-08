using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 5f;
    public float rotationSpeed = 12f;
    public LayerMask groundLayer;

    [Header("Camera & Visuals")]
    public Transform cameraTarget;
    public Transform playerModel;
    public float mouseSensitivity = 0.1f;

    [Header("Gravity")]
    public float gravityForce = 9.81f;
    public float gravityShiftSpeed = 8f;
    public GameObject hologramPrefab;

    private Rigidbody rb;
    private Animator animator;
    private Vector2 moveInput;
    private Vector2 lookInput;
    private Vector2 arrowInput;
    private Vector3 currentGravityDir = Vector3.down;
    private Vector3 pendingGravityDir = Vector3.down;
    private GameObject currentHologram;
    private bool isGrounded;
    private float pitch;
    private float yaw;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.linearDamping = 1f;
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        if (playerModel != null)
            animator = playerModel.GetComponent<Animator>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleCameraLook();
        UpdateAnimations();
    }

    void FixedUpdate()
    {
        CheckGrounded();
        ApplyGravity();
        MoveCharacter();
        AlignToGravity();
    }

    public void OnMove(InputValue value) => moveInput = value.Get<Vector2>();
    public void OnLook(InputValue value) => lookInput = value.Get<Vector2>();
    public void OnArrowKeys(InputValue value) { arrowInput = value.Get<Vector2>(); HandleGravitySelection(); }
    public void OnJump(InputValue value) { if (value.isPressed && isGrounded) rb.AddForce(transform.up * jumpForce, ForceMode.Impulse); }
    public void OnShiftGravity(InputValue value)
    {
        if (value.isPressed && currentHologram != null && currentHologram.activeSelf)
        {
            currentGravityDir = pendingGravityDir;
            currentHologram.SetActive(false);
            rb.linearVelocity = Vector3.zero;
        }
    }

    private void HandleCameraLook()
    {
        if (cameraTarget == null) return;

        yaw += lookInput.x * mouseSensitivity;
        pitch -= lookInput.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, -70f, 70f);

        cameraTarget.localRotation = Quaternion.Euler(pitch, yaw, 0f);
    }

    private void MoveCharacter()
    {
        if (cameraTarget == null) return;

        Vector3 forward = Vector3.ProjectOnPlane(cameraTarget.forward, transform.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cameraTarget.right, transform.up).normalized;

        Vector3 targetMoveDir = (forward * moveInput.y + right * moveInput.x).normalized;
        Vector3 currentVerticalVelocity = Vector3.Project(rb.linearVelocity, transform.up);
        
        rb.linearVelocity = (targetMoveDir * moveSpeed) + currentVerticalVelocity;

        // Character only turns when actually moving
        if (targetMoveDir.sqrMagnitude > 0.01f && playerModel != null)
        {
            Quaternion targetRot = Quaternion.LookRotation(targetMoveDir, transform.up);
            playerModel.rotation = Quaternion.Slerp(playerModel.rotation, targetRot, Time.deltaTime * rotationSpeed);
        }
    }

    private void HandleGravitySelection()
    {
        if (cameraTarget == null || arrowInput.sqrMagnitude < 0.1f) return;
        Vector3 camFwd = Vector3.ProjectOnPlane(cameraTarget.forward, currentGravityDir).normalized;
        Vector3 camRgt = Vector3.ProjectOnPlane(cameraTarget.right, currentGravityDir).normalized;

        if (arrowInput.y > 0.5f) ShowHologram(camFwd);
        else if (arrowInput.y < -0.5f) ShowHologram(-camFwd);
        else if (arrowInput.x > 0.5f) ShowHologram(camRgt);
        else if (arrowInput.x < -0.5f) ShowHologram(-camRgt);
    }

    private void ShowHologram(Vector3 direction)
    {
        pendingGravityDir = direction;
        if (currentHologram == null && hologramPrefab != null) currentHologram = Instantiate(hologramPrefab);
        if (currentHologram != null)
        {
            currentHologram.transform.position = transform.position + (transform.up * 0.5f) + (cameraTarget.forward * 1.5f);
            currentHologram.transform.rotation = Quaternion.FromToRotation(Vector3.up, -pendingGravityDir);
            currentHologram.SetActive(true);
        }
    }

    private void ApplyGravity() => rb.AddForce(currentGravityDir * gravityForce, ForceMode.Acceleration);

    private void AlignToGravity()
    {
        Vector3 targetUp = -currentGravityDir;
        Quaternion targetRot = Quaternion.FromToRotation(transform.up, targetUp) * transform.rotation;
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.fixedDeltaTime * gravityShiftSpeed);
    }

    private void CheckGrounded() => isGrounded = Physics.SphereCast(transform.position + (transform.up * 0.5f), 0.4f, -transform.up, out _, 0.6f, groundLayer);

    public Vector3 GetCurrentGravity()
{
    return currentGravityDir;
}

    private void UpdateAnimations()
    {
        if (animator == null) return;
        Vector3 localVel = transform.InverseTransformDirection(rb.linearVelocity);
        animator.SetFloat("Speed", new Vector2(localVel.x, localVel.z).magnitude);
        animator.SetBool("IsGrounded", isGrounded);
    }
}