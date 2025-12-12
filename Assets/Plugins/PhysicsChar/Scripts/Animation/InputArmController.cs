using UnityEngine;
using UnityEngine.InputSystem;

public class InputArmController : MonoBehaviour
{
    public ArmController armController;

    private InputAction leftClickAction;
    private InputAction rightClickAction;

    private void Start()
    {
        armController = GetComponent<ArmController>();
        InitializeInputActions();
    }

    private void InitializeInputActions()
    {
        // Create input actions for mouse clicks
        leftClickAction = new InputAction("LeftClick", InputActionType.Button, "<Mouse>/leftButton");
        leftClickAction.started += OnLeftClickStarted;
        leftClickAction.canceled += OnLeftClickCanceled;
        leftClickAction.Enable();

        rightClickAction = new InputAction("RightClick", InputActionType.Button, "<Mouse>/rightButton");
        rightClickAction.started += OnRightClickStarted;
        rightClickAction.canceled += OnRightClickCanceled;
        rightClickAction.Enable();
    }

    private void OnLeftClickStarted(InputAction.CallbackContext context)
    {
        armController.ArmHandle(Hands.Left, false);
    }

    private void OnLeftClickCanceled(InputAction.CallbackContext context)
    {
        armController.ArmHandle(Hands.Left, true);
    }

    private void OnRightClickStarted(InputAction.CallbackContext context)
    {
        armController.ArmHandle(Hands.Right, false);
    }

    private void OnRightClickCanceled(InputAction.CallbackContext context)
    {
        armController.ArmHandle(Hands.Right, true);
    }

    private void OnEnable()
    {
        if (leftClickAction != null) leftClickAction.Enable();
        if (rightClickAction != null) rightClickAction.Enable();
    }

    private void OnDisable()
    {
        if (leftClickAction != null) leftClickAction.Disable();
        if (rightClickAction != null) rightClickAction.Disable();
    }

    private void OnDestroy()
    {
        // Clean up input actions
        if (leftClickAction != null)
        {
            leftClickAction.started -= OnLeftClickStarted;
            leftClickAction.canceled -= OnLeftClickCanceled;
            leftClickAction.Dispose();
        }

        if (rightClickAction != null)
        {
            rightClickAction.started -= OnRightClickStarted;
            rightClickAction.canceled -= OnRightClickCanceled;
            rightClickAction.Dispose();
        }
    }
}