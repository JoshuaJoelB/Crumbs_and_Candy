using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CharacterController))]
[DisallowMultipleComponent]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("Maximum movement speed in units per second.")]
    [SerializeField] private float moveSpeed = 3.5f;

    [Tooltip("Acceleration rate (units/sec^2) when speeding up.")]
    [SerializeField] private float acceleration = 12f;

    [Tooltip("Deceleration rate (units/sec^2) when stopping.")]
    [SerializeField] private float deceleration = 14f;

    [Header("Gravity")]
    [SerializeField] private float gravity = -9.81f;

    [Tooltip("Small downward velocity applied while grounded so the controller stays snapped to the ground.")]
    [SerializeField] private float groundedStickVelocity = -2f;

    [Tooltip("Maximum falling speed.")]
    [SerializeField] private float terminalVelocity = -30f;

    [Header("Rotation Settings")]
    [Tooltip("Rotate the player to face the movement direction. Disable if your camera is parented to the player.")]
    [SerializeField] private bool rotateTowardsMovement = true;

    [SerializeField] private bool smoothRotation = true;
    [SerializeField] private float rotationSmoothTime = 0.12f;

    [Header("Camera Alignment")]
    [Tooltip("True = WASD is relative to the camera view. False = relative to world axes.")]
    [SerializeField] private bool useCameraRelative = true;

    [Tooltip("Leave empty to use Camera.main.")]
    [SerializeField] private Transform cameraTransform;

    [Header("Cursor Settings")]
    [SerializeField] private bool autoLockCursor = false;

    [Tooltip("Ignore WASD while the cursor is unlocked (prevents moving while clicking UI).")]
    [SerializeField] private bool blockInputWhenCursorUnlocked = false;

    [Header("Audio")]
    [SerializeField] private AudioClip walkingSfx;

    private CharacterController controller;
    private AudioSource walkingAudioSource;

    private Vector3 currentHorizontalVelocity;
    private float verticalVelocity;
    private float currentYawVelocity;
    private float targetYaw;

    public CharacterController Controller => controller;
    public Vector3 CurrentInput { get; private set; }
    public float MoveSpeed => moveSpeed;
    public bool IsMoving => currentHorizontalVelocity.sqrMagnitude > 0.01f;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        targetYaw = transform.eulerAngles.y;
        walkingAudioSource = GetComponent<AudioSource>();
        if (walkingAudioSource == null) walkingAudioSource = gameObject.AddComponent<AudioSource>();
        walkingAudioSource.playOnAwake = false;
        walkingAudioSource.loop = true;
        walkingAudioSource.clip = walkingSfx;
    }

    private void Start()
    {
        RestoreReturnPosition();

        if (autoLockCursor) LockCursor();

        // Common cause of spinning / sliding: camera parented under a rotating player.
        Transform cam = ResolveCamera();
        if (rotateTowardsMovement && useCameraRelative && cam != null && cam.IsChildOf(transform))
        {
            Debug.LogWarning(
                "[PlayerMovement] The camera is parented under the player while the player rotates " +
                "toward its movement direction. This creates a feedback loop (spinning / sliding). " +
                "Either unparent the camera, or disable 'Rotate Towards Movement'.", this);
        }
    }

    private void OnDisable()
    {
        CurrentInput = Vector3.zero;
        currentHorizontalVelocity = Vector3.zero;
        verticalVelocity = 0f;
        currentYawVelocity = 0f;
        if (walkingAudioSource != null && walkingAudioSource.isPlaying) walkingAudioSource.Stop();
    }

    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        Vector2 input = ReadWASD();
        Vector3 moveDirection = BuildMoveDirection(input);

        UpdateHorizontalVelocity(moveDirection, dt);
        UpdateRotation(moveDirection, dt);
        ApplyMotion(dt);
        UpdateWalkingAudio();
    }

    private void UpdateWalkingAudio()
    {
        if (walkingAudioSource == null || walkingSfx == null) return;
        if (walkingAudioSource.clip != walkingSfx) walkingAudioSource.clip = walkingSfx;

        bool shouldPlay = IsMoving && Time.timeScale > 0f && controller != null && controller.enabled && controller.isGrounded;
        if (shouldPlay)
        {
            if (!walkingAudioSource.isPlaying) walkingAudioSource.Play();
        }
        else
        {
            if (walkingAudioSource.isPlaying) walkingAudioSource.Stop();
        }
    }

    // ---------------------------------------------------------------- input

    private Vector2 ReadWASD()
    {
        if (Keyboard.current == null) return Vector2.zero;
        if (blockInputWhenCursorUnlocked && Cursor.lockState != CursorLockMode.Locked) return Vector2.zero;

        float x = 0f;
        float z = 0f;

        if (Keyboard.current.aKey.isPressed) x -= 1f;
        if (Keyboard.current.dKey.isPressed) x += 1f;
        if (Keyboard.current.sKey.isPressed) z -= 1f;
        if (Keyboard.current.wKey.isPressed) z += 1f;

        return new Vector2(x, z);
    }

    private Vector3 BuildMoveDirection(Vector2 input)
    {
        if (input.sqrMagnitude < 0.0001f) return Vector3.zero;

        Vector3 forward = Vector3.forward;
        Vector3 right = Vector3.right;

        if (useCameraRelative)
        {
            Transform cam = ResolveCamera();
            if (cam != null)
            {
                forward = cam.forward;
                forward.y = 0f;

                // Top-down camera: its forward is (nearly) straight down, so fall back to its up axis.
                if (forward.sqrMagnitude < 0.0001f)
                {
                    forward = cam.up;
                    forward.y = 0f;
                }

                if (forward.sqrMagnitude < 0.0001f) forward = Vector3.forward;

                forward.Normalize();
                right = Vector3.Cross(Vector3.up, forward).normalized;
            }
        }

        Vector3 dir = (right * input.x) + (forward * input.y);

        // Normalized so diagonal movement is never faster than straight movement.
        return Vector3.ClampMagnitude(dir, 1f);
    }

    private Transform ResolveCamera()
    {
        if (cameraTransform != null) return cameraTransform;

        Camera main = Camera.main;
        if (main != null) cameraTransform = main.transform;

        return cameraTransform;
    }

    // ------------------------------------------------------------- movement

    private void UpdateHorizontalVelocity(Vector3 moveDirection, float dt)
    {
        Vector3 targetVelocity = moveDirection * moveSpeed;
        float rate = moveDirection.sqrMagnitude > 0.0001f ? acceleration : deceleration;

        currentHorizontalVelocity = Vector3.MoveTowards(currentHorizontalVelocity, targetVelocity, rate * dt);

        // Exposed for the Animator (0..1 blend).
        CurrentInput = moveSpeed > 0.01f ? currentHorizontalVelocity / moveSpeed : Vector3.zero;
    }

    private void UpdateRotation(Vector3 moveDirection, float dt)
    {
        if (!rotateTowardsMovement) return;

        // Only update the target yaw while there is input, so the player keeps facing
        // its last direction when it stops.
        if (moveDirection.sqrMagnitude > 0.0001f)
        {
            targetYaw = Mathf.Atan2(moveDirection.x, moveDirection.z) * Mathf.Rad2Deg;
        }

        if (smoothRotation)
        {
            float yaw = Mathf.SmoothDampAngle(
                transform.eulerAngles.y,
                targetYaw,
                ref currentYawVelocity,
                Mathf.Max(0.01f, rotationSmoothTime),
                Mathf.Infinity,
                dt);

            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0f, targetYaw, 0f);
        }
    }

    private void ApplyMotion(float dt)
    {
        if (controller == null || !controller.enabled || !controller.gameObject.activeInHierarchy) return;

        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = groundedStickVelocity;
        }

        verticalVelocity += gravity * dt;
        if (verticalVelocity < terminalVelocity) verticalVelocity = terminalVelocity;

        Vector3 motion = currentHorizontalVelocity + (Vector3.up * verticalVelocity);
        controller.Move(motion * dt);
    }

    // ------------------------------------------------------------- position

    private void RestoreReturnPosition()
    {
        if (!BattleTransfer.hasReturnPosition) return;
        if (BattleTransfer.explorationScene != SceneManager.GetActiveScene().name) return;

        // Save the real state instead of forcing the controller on/off.
        bool wasEnabled = controller.enabled;
        controller.enabled = false;

        transform.position = BattleTransfer.playerReturnPosition;

        // Critical: otherwise the CharacterController still uses its old internal position
        // for one frame and depenetrates the player somewhere else.
        Physics.SyncTransforms();

        controller.enabled = wasEnabled;

        // Clear all motion state so the teleport doesn't inherit velocity from the battle.
        verticalVelocity = 0f;
        currentHorizontalVelocity = Vector3.zero;
        currentYawVelocity = 0f;
        targetYaw = transform.eulerAngles.y;

        BattleTransfer.hasReturnPosition = false;
    }
}