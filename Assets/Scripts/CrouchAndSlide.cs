using UnityEngine;
using StarterAssets;
using System.Collections;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(FirstPersonController))]
public class CrouchAndSlide : MonoBehaviour
{
    [Header("Movement Settings")]
    public float crouchSpeed = 2.0f;
    public float slideSpeed = 12f;
    public float slideDuration = 1.0f;
    public float slideCooldown = 1.0f;

    [Header("Physical Settings")]
    public float crouchHeight = 0.9f;
    public float cameraDropAmount = 0.6f;
    public float cameraSmoothTime = 10f;

    [Header("Visual Settings")]
    public Transform playerModel;

    [Header("Collision Settings")]
    public LayerMask ceilingLayerMask = ~0;

    private CharacterController _controller;
    private FirstPersonController _fpsController;
    private StarterAssetsInputs _input;
    private GameObject _cameraTarget;

    private float defaultHeight;
    private Vector3 defaultCenter;
    private float defaultCamHeight;
    private float targetCamHeight;
    private float defaultSprintSpeed;
    private float defaultMoveSpeed;
    private Vector3 defaultModelScale;

    private bool isSliding = false;
    private float lastSlideTime;
    private bool wasCrouchPressedLastFrame = false;

    void Start()
    {
        _controller = GetComponent<CharacterController>();
        _fpsController = GetComponent<FirstPersonController>();
        _input = GetComponent<StarterAssetsInputs>();

        defaultHeight = _controller.height;
        defaultCenter = _controller.center;
        defaultSprintSpeed = _fpsController.SprintSpeed;
        defaultMoveSpeed = _fpsController.MoveSpeed;

        if (playerModel != null) defaultModelScale = playerModel.localScale;

        if (_fpsController.CinemachineCameraTarget != null)
        {
            _cameraTarget = _fpsController.CinemachineCameraTarget;
            defaultCamHeight = _cameraTarget.transform.localPosition.y;
            targetCamHeight = defaultCamHeight;
        }
    }

    void Update()
    {
        HandleCameraPosition();

        if (isSliding) return;

        bool isMoving = _controller.velocity.magnitude > 0.1f;
        bool isSprinting = _input.sprint;
        bool isCrouchHeld = _input.crouch;
        bool isGrounded = _controller.isGrounded;

        if (isCrouchHeld && !wasCrouchPressedLastFrame && isSprinting && isMoving && isGrounded)
        {
            if (Time.time > lastSlideTime + slideCooldown)
            {
                StartCoroutine(SlideRoutine());
                wasCrouchPressedLastFrame = isCrouchHeld;
                return;
            }
        }

        bool areWePhysicallyCrouched = _controller.height < defaultHeight - 0.1f;
        bool roofAbove = CheckRoof();

        if (isCrouchHeld)
        {
            ApplyCrouch();
        }
        else
        {
            if (areWePhysicallyCrouched && roofAbove)
            {
                ApplyCrouch();
            }
            else
            {
                ApplyStand();
            }
        }

        wasCrouchPressedLastFrame = isCrouchHeld;
    }

    IEnumerator SlideRoutine()
    {
        isSliding = true;
        ApplyCrouch();

        _fpsController.SprintSpeed = slideSpeed;
        _fpsController.MoveSpeed = slideSpeed;

        float timer = 0f;
        while (timer < slideDuration)
        {
            timer += Time.deltaTime;
            if (!_controller.isGrounded) break;
            yield return null;
        }

        _fpsController.SprintSpeed = defaultSprintSpeed;
        _fpsController.MoveSpeed = defaultMoveSpeed;

        lastSlideTime = Time.time;
        isSliding = false;
    }

    void ApplyCrouch()
    {
        if (_controller.height != crouchHeight)
        {
            _controller.height = crouchHeight;
            _controller.center = new Vector3(0, crouchHeight / 2f, 0);
            targetCamHeight = defaultCamHeight - cameraDropAmount;

            if (!isSliding)
            {
                _fpsController.MoveSpeed = crouchSpeed;
                _fpsController.SprintSpeed = crouchSpeed;
            }

            if (playerModel != null)
            {
                float ratio = crouchHeight / defaultHeight;
                playerModel.localScale = new Vector3(defaultModelScale.x, defaultModelScale.y * ratio, defaultModelScale.z);
            }
        }
    }

    void ApplyStand()
    {
        if (_controller.height != defaultHeight)
        {
            _controller.Move(Vector3.up * 0.1f);

            _controller.height = defaultHeight;
            _controller.center = defaultCenter;
            targetCamHeight = defaultCamHeight;

            _fpsController.MoveSpeed = defaultMoveSpeed;
            _fpsController.SprintSpeed = defaultSprintSpeed;

            if (playerModel != null) playerModel.localScale = defaultModelScale;
        }
    }

    void HandleCameraPosition()
    {
        if (_cameraTarget != null)
        {
            Vector3 currentPos = _cameraTarget.transform.localPosition;
            float newY = Mathf.Lerp(currentPos.y, targetCamHeight, Time.deltaTime * cameraSmoothTime);
            _cameraTarget.transform.localPosition = new Vector3(currentPos.x, newY, currentPos.z);
        }
    }

    bool CheckRoof()
    {
        Vector3 origin = transform.position + Vector3.up * (crouchHeight - 0.2f);
        float distanceToCheck = (defaultHeight - crouchHeight) - 0.2f;
        float radius = _controller.radius * 0.85f;

        RaycastHit hit;

        if (Physics.SphereCast(origin, radius, Vector3.up, out hit, distanceToCheck, ceilingLayerMask, QueryTriggerInteraction.Ignore))
        {
            if (hit.collider.gameObject != gameObject)
            {
                return true;
            }
        }

        return false;
    }
}