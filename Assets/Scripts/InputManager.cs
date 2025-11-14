using UnityEngine;
using UnityEngine.InputSystem;
using Utils;

public class InputManager : Singleton<InputManager>
{
    [Header("Input Values")]
    public Vector2 MoveInput { get; private set; }
    public Vector2 LookInput { get; private set; }
    public bool IsSprintPressed { get; private set; }
    public bool IsJumpPressed { get; private set; }
    public bool IsCrouchPressed { get; private set; }
    public bool IsInteractPressed { get; private set; }

    private Controls controls;

    protected override void Awake()
    {
        base.Awake();

        // Prevent double creation on scene reload
        if (controls == null)
            controls = new Controls();

        BindInputs();
    }

    private void BindInputs()
    {
        // --- Movement ---
        controls.Player.Move.performed += ctx => MoveInput = ctx.ReadValue<Vector2>();
        controls.Player.Move.canceled += _ => MoveInput = Vector2.zero;

        // --- Look ---
        controls.Player.Look.performed += ctx => LookInput = ctx.ReadValue<Vector2>();
        controls.Player.Look.canceled += _ => LookInput = Vector2.zero;

        // --- Sprint ---
        controls.Player.Sprint.started += _ => IsSprintPressed = true;
        controls.Player.Sprint.canceled += _ => IsSprintPressed = false;

        // --- Jump ---
        controls.Player.Jump.started += _ => IsJumpPressed = true;

        // --- Crouch ---
        controls.Player.Crouch.started += _ => IsCrouchPressed = true;
        controls.Player.Crouch.canceled += _ => IsCrouchPressed = false;

        // --- Interact ---
        controls.Player.Interact.started += _ => IsInteractPressed = true;
    }

    private void OnEnable()
    {
        if (controls != null)
            controls.Player.Enable();
    }

    private void OnDisable()
    {
        // FIX: Prevents null exception on scene reload
        if (controls != null)
            controls.Player.Disable();
    }

    private void LateUpdate()
    {
        // Reset one-frame actions AFTER being read by gameplay systems
        IsJumpPressed = false;
        IsInteractPressed = false;
    }
}
