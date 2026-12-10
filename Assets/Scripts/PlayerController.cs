using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private InputSystem_Actions controls;
    private Vector2 moveInput;
    private CharacterController characterController;
    public Transform camTransform;
    private Vector3 moveChar;

    [Header("Movement")]
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float sprintSpeed = 5.5f;
    public float speed;

    [Header("Stamina")]
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float sprintDrainPerSecond = 25f;
    [SerializeField] private float staminaRegenPerSecond = 15f;
    [SerializeField] private float staminaRegenDelay = 0.75f;

    private Vector3 velocity;
    private float currentStamina;
    private float regenTimer;

    public bool IsMoving { get; private set; }
    public bool IsSprinting { get; private set; }
    public bool IsGrounded => characterController != null && characterController.isGrounded;
    public float PlanarSpeed => characterController != null
        ? new Vector2(characterController.velocity.x, characterController.velocity.z).magnitude
        : 0f;
    public float MaxStamina => maxStamina;
    public float CurrentStamina => currentStamina;
    public float Stamina01 => maxStamina <= 0f ? 0f : currentStamina / maxStamina;

    void Awake()
    {
        controls = new InputSystem_Actions();
        characterController = GetComponent<CharacterController>();
        currentStamina = maxStamina;
    }

    void OnEnable()
    {
        controls.Player.Enable();
    }

    void OnDisable()
    {
        controls.Player.Disable();
        IsMoving = false;
        IsSprinting = false;
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        Vector3 camforward = camTransform.forward;
        Vector3 camRight = camTransform.right;

        camforward.y = 0f;
        camRight.y = 0f;

        camforward.Normalize();
        camRight.Normalize();

        moveInput = controls.Player.Move.ReadValue<Vector2>();
        IsMoving = moveInput.sqrMagnitude > 0.0001f;

        UpdateStamina();

        moveChar = camRight * moveInput.x + camforward * moveInput.y;

        if (characterController.isGrounded && velocity.y < 0f)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;

        float moveSpeed = IsSprinting ? sprintSpeed : speed;
        Vector3 finalMove = (moveChar * moveSpeed) + new Vector3(0, velocity.y, 0);

        characterController.Move(finalMove * Time.deltaTime);
    }

    private void UpdateStamina()
    {
        bool wantsToSprint = controls.Player.Sprint.IsPressed();
        IsSprinting = wantsToSprint && IsMoving && currentStamina > 0.01f;

        if (IsSprinting)
        {
            currentStamina -= sprintDrainPerSecond * Time.deltaTime;
            regenTimer = staminaRegenDelay;
        }
        else if (regenTimer > 0f)
        {
            regenTimer -= Time.deltaTime;
        }
        else
        {
            currentStamina += staminaRegenPerSecond * Time.deltaTime;
        }

        currentStamina = Mathf.Clamp(currentStamina, 0f, maxStamina);
    }
}
