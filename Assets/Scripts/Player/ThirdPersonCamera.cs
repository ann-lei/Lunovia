using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target;
    public Vector3 targetOffset = new Vector3(0f, 1.5f, 0f);

    [Header("Distance")]
    public float distance = 5f;
    public float minDistance = 1.5f;
    public float maxDistance = 10f;
    public float zoomSpeed = 4f;
    public float zoomSmoothTime = 0.1f;

    [Header("Rotation")]
    public float sensitivity = 0.2f;
    public float minVerticalAngle = -30f;
    public float maxVerticalAngle = 60f;

    [Header("Collision")]
    public float collisionRadius = 0.3f;
    public LayerMask collisionMask = ~0; // uncheck TreeCollider layer in Inspector

    public static ThirdPersonCamera Instance { get; private set; }

    private float _yaw;
    private float _pitch = 20f;
    private float _currentDistance;
    private float _zoomVelocity;
    private bool _cursorLocked;

    void Awake() { Instance = this; }

    void Start()
    {
        _currentDistance = distance;
        SetCursorLock(true);
    }

    public void LockCursor() { SetCursorLock(true); }

    public void SnapToTarget()
    {
        if (target == null) return;
        Quaternion rot   = Quaternion.Euler(_pitch, _yaw, 0f);
        Vector3    pivot = target.position + targetOffset;
        transform.position = pivot + rot * Vector3.back * _currentDistance;
        transform.rotation = rot;
    }

    void Update()
    {
        var kb = Keyboard.current;
        var mouse = Mouse.current;

        // UI panels override cursor lock
        bool inventoryOpen   = InventoryUI.Instance != null && InventoryUI.Instance._open;
        bool shopOpen        = ShopUI.Instance != null && ShopUI.Instance.IsOpen;
        bool fastTravelOpen  = FastTravelUI.Instance != null && FastTravelUI.Instance.IsOpen;
        if (inventoryOpen || shopOpen || fastTravelOpen) { SetCursorLock(false); return; }

        // Escape unlocks cursor, left click re-locks
        if (kb != null && kb.escapeKey.wasPressedThisFrame)
            SetCursorLock(false);
        if (!_cursorLocked && mouse != null && mouse.leftButton.wasPressedThisFrame)
            SetCursorLock(true);

        // Zoom with scroll wheel
        if (mouse != null)
        {
            float scroll = mouse.scroll.ReadValue().y;
            if (scroll != 0f)
                distance = Mathf.Clamp(distance - scroll * 0.5f, minDistance, maxDistance);
        }

        _currentDistance = Mathf.SmoothDamp(
            _currentDistance, distance, ref _zoomVelocity, zoomSmoothTime);
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Orbit with mouse delta when cursor is locked
        if (_cursorLocked)
        {
            var mouse = Mouse.current;
            if (mouse != null)
            {
                Vector2 delta = mouse.delta.ReadValue();
                _yaw   += delta.x * sensitivity;
                _pitch -= delta.y * sensitivity;
                _pitch = Mathf.Clamp(_pitch, minVerticalAngle, maxVerticalAngle);
            }
        }

        Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        Vector3 pivotWorld = target.position + targetOffset;

        Vector3 direction = rotation * Vector3.back;
        float actualDistance = _currentDistance;


        transform.position = pivotWorld + direction * actualDistance;
        transform.rotation = rotation;
    }

    void SetCursorLock(bool locked)
    {
        _cursorLocked = locked;
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
