using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class AddForceController : MonoBehaviour
{
    public InputActionReference moveAction;   // Vector2 input
    public InputActionReference runAction;    // Button input
    public float walkSpeed = 10f;
    public float runSpeed = 20f;
    public float maxSpeed = 5f;

    private Rigidbody rb;
    private Vector2 moveInput;
    private bool isRunning;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        moveAction.action.performed += OnMove;
        moveAction.action.canceled += OnMove;

        runAction.action.Enable();
        runAction.action.performed += ctx => isRunning = true;
        runAction.action.canceled += ctx => isRunning = false;
    }

    private void OnDisable()
    {
        moveAction.action.performed -= OnMove;
        moveAction.action.canceled -= OnMove;
        moveAction.action.Disable();

        runAction.action.performed -= ctx => isRunning = true;
        runAction.action.canceled -= ctx => isRunning = false;
        runAction.action.Disable();
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        float speed = isRunning ? runSpeed : walkSpeed;

        Vector3 moveDirection = transform.forward * moveInput.y + transform.right * moveInput.x;

        Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        if (horizontalVelocity.magnitude < maxSpeed)
        {
            rb.AddForce(moveDirection * speed, ForceMode.Force);
        }

        horizontalVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        if (horizontalVelocity.magnitude > maxSpeed)
        {
            horizontalVelocity = horizontalVelocity.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(horizontalVelocity.x, rb.linearVelocity.y, horizontalVelocity.z);
        }
    }
}
