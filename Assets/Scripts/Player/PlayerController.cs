using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 4f;
    public float sprintSpeed = 8f;
    public float jumpHeight = 1.5f;
    public float gravity = -20f;
    public float rotationSmoothTime = 0.1f;

    private StaminaSystem _stamina;

    [Header("References")]
    public Transform cameraTransform;
    [Tooltip("Raise the model so feet sit on the floor. Tune this once in the Inspector.")]
    public float modelGroundOffset = 0f;

    private CharacterController _controller;
    private Animator _animator;
    private Vector3 _velocity;
    private float _rotationVelocity;

    static readonly int HashSpeed       = Animator.StringToHash("Speed");
    static readonly int HashIsGrounded  = Animator.StringToHash("IsGrounded");
    static readonly int HashIsCrouching = Animator.StringToHash("IsCrouching");
    static readonly int HashJump        = Animator.StringToHash("Jump");

    void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _animator   = GetComponentInChildren<Animator>();

        if (_animator != null && modelGroundOffset != 0f)
        {
            Vector3 lp = _animator.transform.localPosition;
            lp.y = modelGroundOffset;
            _animator.transform.localPosition = lp;
        }

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        _stamina = GetComponent<StaminaSystem>() ?? GetComponentInChildren<StaminaSystem>();
    }

    public void ResetVelocity() { _velocity = Vector3.zero; }

    void Start()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnChanged += RefreshMaxStamina;
    }

    void RefreshMaxStamina()
    {
        if (_stamina == null) return;
        int bonus = InventoryManager.Instance != null ? InventoryManager.Instance.TotalStamina() : 0;
        _stamina.MaximumStamina = 100f + bonus;
    }

    void Update()
    {
        if (!_controller.enabled) return;
        bool grounded = _controller.isGrounded;
        if (grounded && _velocity.y < 0f)
            _velocity.y = -2f;

        // Read keyboard input
        var kb = Keyboard.current;
        if (kb == null) return;

        float moveX = 0f, moveZ = 0f;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed)    moveZ =  1f;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed)  moveZ = -1f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveX =  1f;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed)  moveX = -1f;

        bool wantsToSprint = kb.leftShiftKey.isPressed;
        bool crouching     = kb.cKey.isPressed;

        bool canSprint = _stamina == null || _stamina.CanSprint;
        bool sprinting = wantsToSprint && canSprint;

        if (_stamina != null)
        {
            if (sprinting) _stamina.DrainStamina();
            else           _stamina.RegenStamina();
        }
        float speedBonus = InventoryManager.Instance != null ? InventoryManager.Instance.TotalSpeed() : 0;
        float speed = crouching ? walkSpeed * 0.5f : sprinting ? sprintSpeed + speedBonus : walkSpeed + speedBonus;


        // Move relative to camera's horizontal direction
        Vector3 forward = cameraTransform != null
            ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized
            : Vector3.forward;
        Vector3 right = cameraTransform != null
            ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized
            : Vector3.right;

        Vector3 move = (forward * moveZ + right * moveX);
        if (move.magnitude > 1f) move.Normalize();

        if (move.magnitude > 0.1f)
        {
            float targetAngle = Mathf.Atan2(move.x, move.z) * Mathf.Rad2Deg;
            float smoothAngle = Mathf.SmoothDampAngle(
                transform.eulerAngles.y, targetAngle,
                ref _rotationVelocity, rotationSmoothTime);
            transform.rotation = Quaternion.Euler(0f, smoothAngle, 0f);
        }

        _controller.Move(move * speed * Time.deltaTime);

        // Jump
        bool jumping = kb.spaceKey.wasPressedThisFrame && grounded;
        if (jumping)
        {
            _velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            if (_animator != null) _animator.SetTrigger(HashJump);
        }

        // Gravity
        _velocity.y += gravity * Time.deltaTime;
        _controller.Move(_velocity * Time.deltaTime);

        // Animator
        if (_animator != null)
        {
            float normalizedSpeed = move.magnitude > 0.1f
                ? (sprinting ? 1f : 0.5f)
                : 0f;
            _animator.SetFloat(HashSpeed,        normalizedSpeed, 0.1f, Time.deltaTime);
            _animator.SetBool(HashIsGrounded,    grounded);
            _animator.SetBool(HashIsCrouching,   crouching);
        }
    }
}
