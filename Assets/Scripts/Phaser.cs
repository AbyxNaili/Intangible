using StarterAssets;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(CharacterController))]
public class Phaser : MonoBehaviour
{
    [Header("Visual Phasing")]
    [SerializeField] private ScriptableRendererFeature phasingFeature;
    [SerializeField] private ScriptableRendererFeature redMaterialPhasingFeature;
    [SerializeField] private ScriptableRendererFeature blueMaterialPhasingFeature;
    [SerializeField] private ScriptableRendererFeature purpleMaterialPhasingFeature;

    [Header("Phasing Settings")]
    [Tooltip("Layer index of the 'Phasing' layer (player will be switched to this while phasing).")]
    public int phasingLayer = 9;

    [Tooltip("Layer mask that represents world geometry that the player normally collides with.")]
    public LayerMask worldLayers;

    [Tooltip("Layer mask of surfaces that cannot be phased through (explicitly blocked even when phasing).")]
    public LayerMask unphaseableLayers;

    [Tooltip("How far (meters) we allow the player to travel/attempt to travel while phasing when checking safety on exit.")]
    public float maxExitSearchDistance = 5f;

    [Tooltip("Nudge step when searching backward for a safe exit (meters).")]
    public float exitStep = 0.1f;

    [Tooltip("Optional: maximum forward check distance to detect a wall in front when starting phase.")]
    public float frontSweepDistance = 0.5f;

    [Header("Phasing Movement Tuning (minimal)")]
    [Tooltip("Extra downward speed (m/s) applied while phased and stationary.")]
    public float stationaryDownSpeed = 2.0f;

    [Tooltip("Optional multiplier to movement speed while phasing (1 = unchanged).")]
    public float phasingSpeedMultiplier = 1.0f;

    // tuning for unsticking behavior
    [Header("Unstick Tuning")]
    [Tooltip("Multiplier applied to phasing movement while un-sticking (0..1). Lower = slower movement while unstick).")]
    public float unstickSpeedMultiplier = 0.25f;
    [Tooltip("How long (seconds) the unstick slow-down lasts after pressing phase to unstick.")]
    public float unstickDuration = 0.6f;

    [Header("Phasing Dash")]
    [Tooltip("Dash distance while phased (meters).")]
    public float dashDistance = 6f;
    [Tooltip("Time to complete dash (seconds). Shorter = snappier).")]
    public float dashTime = 0.12f;
    [Tooltip("Cooldown between dashes (seconds).")]
    public float dashCooldown = 0.8f;

    private Vector3 _dashVelocity = Vector3.zero;
    private float _dashEndTime = 0f;
    private float _lastDashTime = -10f;
    private bool _isDashing = false;
    private float _originalGravityValue;
    private bool _isCurrentlyEjecting = false;

    [Header("References")]
    public CharacterController characterController;
    public Transform cameraTransform;
    [SerializeField] private FirstPersonController _fpsController;
    //public PhasingPostFX postFX;

    private StarterAssetsInputs starterInputs;

    // internal
    private int savedLayer;
    private bool isPhasing = false;
    private bool isStuck = false;
    // internal unstick state
    private bool isUnsticking = false;
    private float unstickEndTime = 0f;

    // When player tries to stop phasing while overlapping, we set this flag
    // and only stop phasing once the player is no longer overlapping world geometry.
    private bool stopRequestedPending = false;

    public bool IsPhasing => isPhasing;
    public bool IsStuck => isStuck;

    public bool IsUnsticking => isUnsticking;
    public bool IsStopRequestedPending => stopRequestedPending;

    public float CurrentPhasingSpeedMultiplier => isUnsticking ? (phasingSpeedMultiplier * unstickSpeedMultiplier) : phasingSpeedMultiplier;

    public float CurrentStationaryDownSpeed => isUnsticking ? (stationaryDownSpeed * unstickSpeedMultiplier) : stationaryDownSpeed;    

    private void Awake()
    {
        if (characterController == null) characterController = GetComponent<CharacterController>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        starterInputs = GetComponent<StarterAssetsInputs>();

        TriggerPhasingOverlays(false);

        if (phasingLayer >= 0 && phasingLayer <= 31)
        {
            int worldLayerMask = worldLayers.value;
            for (int i = 0; i < 32; i++)
            {
                if (((worldLayerMask >> i) & 1) == 1)
                    Physics.IgnoreLayerCollision(phasingLayer, i, true);
            }
            EnsureCollisionsWithUnphaseable();
        }
    }

    private void Start()
    {
        if (_fpsController == null) _fpsController = GetComponent<FirstPersonController>();
    }

    private void Update()
    {
        // If stuck, don't process phasing input toggles here except to allow StartPhase to unstick.
        // Still allow StartPhase to be triggered so the player can unstick by pressing phase.

        bool wantPhase = false;
        if (starterInputs != null)
        {
            //Debug.Log("Phasing = " + starterInputs.phase);
            wantPhase = starterInputs.phase;
        }

        if (starterInputs != null && !isPhasing)
        {
            starterInputs.dash = false;
        }

        // If a stop was previously requested but the player re-holds phase, cancel the pending stop.
        if (stopRequestedPending && wantPhase)
        {
            stopRequestedPending = false;
        }

        if (wantPhase && !isPhasing)
        {
            //Debug.Log("Player requested phase input.");
            StartPhase();
        }

        else if (!wantPhase && isPhasing)
        {
            //Debug.Log("Player released phase input.");
            StopPhase();
        }

        // tick down unstick window
        if (isUnsticking && Time.time >= unstickEndTime)
        {
            isUnsticking = false;
        }

        if (isPhasing)
        {
            ApplyStationarySink();
        }

        // If a stop is pending, check every frame whether we are still overlapping world geometry.
        // Once we are no longer overlapping, actually stop phasing (restore layer).
        if (stopRequestedPending)
        {
            if (!IsOverlappingWorld(transform.position))
            {
                stopRequestedPending = false;
                RestoreLayer(); // stops phasing immediately (we're safe)
            }
            // otherwise keep phasing until we are free
        }

        if (isPhasing && !_isDashing)
        {
            if (starterInputs.dash)
            {
                AttemptDash();
                // reset
                starterInputs.dash = false;
            }
        }

        if (_isDashing)
        {
            float remaining = _dashEndTime - Time.time;
            float dt = Time.deltaTime;
            // step time for this frame (don't overshoot)
            float stepDt = Mathf.Max(0f, Mathf.Min(dt, remaining));
            if (stepDt > 0f)
            {
                Vector3 move = _dashVelocity * stepDt;
                // Move composes with whatever FirstPersonController is doing
                characterController.Move(move);
            }

            // if dash time elapsed, stop dashing
            if (Time.time >= _dashEndTime)
            {
                _isDashing = false;
                _dashVelocity = Vector3.zero;
            }
        }
    }

    public void StartPhase()
    {
        // If we were stuck, unstick: re-enable the controller so StartPhase can proceed cleanly.
        if (isStuck)
        {
            // Re-enable movement/collisions before entering phase
            if (characterController != null) characterController.enabled = true;
            isStuck = false;

            // begin a short "unstick" slow-down window so we don't blast out too fast
            isUnsticking = true;
            unstickEndTime = Time.time + unstickDuration;
        }

        // If a stop was pending and the player decides to re-phase, cancel the pending stop.
        if (stopRequestedPending)
            stopRequestedPending = false;

        if (isPhasing) return;
        // clear any queued dash from before phasing (defensive)
        if (starterInputs != null)
            starterInputs.dash = false;


        // quick guard: if there's an unphaseable wall immediately in front we can optionally block starting
        if (IsFacingUnphaseable())
        {
            // Optionally give feedback to player (sound, UI) that they cannot start phasing into this surface
            Debug.Log("Cannot phase into unphaseable surface.");
            // Still allow phasing but blocked movement will occur — change behavior as desired.
        }

        savedLayer = gameObject.layer;
        gameObject.layer = phasingLayer;
        EnsureCollisionsWithUnphaseable();
        isPhasing = true;

        TriggerPhasingOverlays(true);

        //if (postFX != null) postFX.SetPhasing(true);
    }

    public void StopPhase()
    {
        if (!isPhasing) return;

        // If we're overlapping world geometry when trying to stop, do not stop immediately.
        // Instead *request* a stop and continue phasing until we are no longer overlapping.
        Vector3 startPos = transform.position;
        if (IsOverlappingWorld(startPos))
        {
            // set the pending flag and return. Actual stopping will happen in Update when free.
            stopRequestedPending = true;
            return;
        }

        // otherwise behave as before (safety exit)
        StartCoroutine(ExitPhaseSafety());
    }

    public void AttemptDash()
    {
        if (!isPhasing) return;
        if (_isDashing) return;
        if (Time.time < _lastDashTime + dashCooldown) return;
        if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;

        Vector3 dir = transform.forward.normalized;
        Vector3 originTop = transform.position + Vector3.up * (characterController.height * 0.5f);
        Vector3 originBottom = transform.position - Vector3.up * (characterController.height * 0.5f);
        float radius = characterController.radius;

        // Check for unphaseable obstacles along dash path
        RaycastHit hit;
        float allowedDistance = dashDistance;
        if (Physics.CapsuleCast(originBottom, originTop, radius, dir, out hit, dashDistance, unphaseableLayers, QueryTriggerInteraction.Ignore))
        {
            // stop just before impact; account for radius and a tiny margin
            allowedDistance = Mathf.Max(0f, hit.distance - (radius + 0.05f));
        }

        // If dashTime is extremely small, clamp to small value to avoid division by zero
        float effectiveDashTime = Mathf.Max(0.0001f, dashTime);

        // compute additive dash velocity (meters / second)
        _dashVelocity = dir * (allowedDistance / effectiveDashTime);
        _dashEndTime = Time.time + effectiveDashTime;
        _isDashing = true;
        _lastDashTime = Time.time;
    }

    bool IsPlayerProvidingMovement()
    {
        if (starterInputs != null)
            return starterInputs.move.sqrMagnitude > 0.0001f;
        // fallback: legacy axes
        return Input.GetAxisRaw("Horizontal") != 0f || Input.GetAxisRaw("Vertical") != 0f;
    }

    void ApplyStationarySink()
    {
        if (characterController == null) return;
        // only sink when totally stationary
        if (!IsPlayerProvidingMovement())
        {
            float downSpeed = CurrentStationaryDownSpeed;
            Vector3 down = Vector3.down * downSpeed * Time.deltaTime;
            characterController.Move(down);
            //characterController.Move(down + new Vector3(0, 0, 0.001f * Time.deltaTime)); // wake up command, something to do with jittering.
        }
    }

    private void BecomeStuck()
    {
        // restore layer so we appear non-phased to the world, but disable the character controller so physics doesn't resolve us out
        gameObject.layer = savedLayer;
        isPhasing = false;
        isStuck = true;

        if (characterController != null)
        {
            // disable the controller so Unity doesn't try to auto-separate us (we want to remain stuck)
            characterController.enabled = false;
        }

        // (optional) play UI hint or sound here to tell player they're stuck
        Debug.Log("[Phaser] Player became stuck - press Phase to unstick.");
    }

    private IEnumerator ExitPhaseSafety()
    {
        // restore layer only after we ensure safe
        Vector3 startPos = transform.position;
        // Test if overlap with world geometry
        if (!IsOverlappingWorld(startPos))
        {
            // safe, can restore immediately
            RestoreLayer();
            yield break;
        }

        // We are overlapping; attempt to nudge backwards along camera forward direction
        Vector3 backDir = -GetForwardDirectionFlattened();
        float moved = 0f;
        bool foundSafe = false;
        Vector3 candidate = startPos;

        int tries = Mathf.CeilToInt(maxExitSearchDistance / exitStep);
        for (int i = 0; i < tries; i++)
        {
            candidate += backDir * exitStep;
            moved += exitStep;

            if (!IsOverlappingWorld(candidate))
            {
                foundSafe = true;
                break;
            }

            yield return null; // allow a frame to breathe; not strictly necessary
        }

        if (foundSafe)
        {
            // Move character to candidate safely
            // Disable controller while teleporting to avoid physics issues
            characterController.enabled = false;
            transform.position = candidate;
            characterController.enabled = true;
        }
        else
        {
            // If we couldn't find a safe position, fallback: teleport to nearest non-overlapping point by raycast back to camera
            // For safety, move the player upward and backward a bit
            characterController.enabled = false;
            transform.position = startPos + backDir * maxExitSearchDistance + Vector3.up * 1.0f;
            characterController.enabled = true;
        }

        RestoreLayer();
        yield break;
    }

    private void RestoreLayer()
    {
        gameObject.layer = savedLayer;
        isPhasing = false;

        TriggerPhasingOverlays(false);

        //if (postFX != null) postFX.SetPhasing(false);
    }

    // returns true if a capsule overlap at 'pos' intersects any world layers
    bool IsOverlappingWorld(Vector3 pos)
    {
        float radius = characterController.radius;
        float height = Mathf.Max(characterController.height, radius * 2f);
        Vector3 bottom = pos + Vector3.up * radius;
        Vector3 top = pos + Vector3.up * (height - radius);

        Collider[] overlaps = Physics.OverlapCapsule(bottom, top, radius, worldLayers, QueryTriggerInteraction.Ignore);
        return overlaps.Length > 0;
    }

    // basic facing check for unphaseable surfaces in front of camera/player
    bool IsFacingUnphaseable()
    {
        if (cameraTransform == null) return false;
        Vector3 origin = cameraTransform.position;
        Vector3 dir = cameraTransform.forward;
        float radius = characterController.radius;
        float height = Mathf.Max(characterController.height, radius * 2f);
        Vector3 bottom = origin - Vector3.up * (height * 0.5f) + Vector3.up * radius;
        Vector3 top = origin + Vector3.up * (height * 0.5f) - Vector3.up * radius;

        RaycastHit hit;
        if (Physics.CapsuleCast(bottom, top, radius * 0.5f, dir, out hit, frontSweepDistance, unphaseableLayers, QueryTriggerInteraction.Ignore))
            return true;

        return false;
    }

    // Helper: forward direction on horizontal plane to nudge back without vertical bias
    Vector3 GetForwardDirectionFlattened()
    {
        Vector3 f = cameraTransform ? cameraTransform.forward : transform.forward;
        f.y = 0;
        if (f.sqrMagnitude < 0.001f) return transform.forward;
        return f.normalized;
    }

    // ensure collisions between phasingLayer and every unphaseable layer are enabled
    void EnsureCollisionsWithUnphaseable()
    {
        if (phasingLayer < 0 || phasingLayer > 31) return;

        int mask = unphaseableLayers.value;
        for (int i = 0; i < 32; i++)
        {
            int bit = 1 << i;
            if ((mask & bit) == 0) continue; // this layer not in unphaseable
                                             // make sure collisions are NOT ignored between phasing layer and this layer
            Physics.IgnoreLayerCollision(phasingLayer, i, false);
        }
    }

    void TriggerPhasingOverlays(bool status)
    {
        if(phasingFeature!=null)
            phasingFeature.SetActive(status);
        if(redMaterialPhasingFeature!=null)
            redMaterialPhasingFeature.SetActive(status);
        if(blueMaterialPhasingFeature != null)
            blueMaterialPhasingFeature .SetActive(status);
        if (purpleMaterialPhasingFeature != null)
            purpleMaterialPhasingFeature.SetActive(status);
    }

    public void LaunchPlayer(Vector3 direction, float speed)
    {
        // We use a Coroutine or a simple velocity override
        // If you are using StarterAssets, we can simply apply a burst of movement
        StopCoroutine("EjectionRoutine");
        StartCoroutine(EjectionRoutine(direction, speed));
    }
    private IEnumerator EjectionRoutine(Vector3 dir, float speed)
    {
        if (_fpsController == null) yield break;
        if (!_isCurrentlyEjecting)
        {
            _originalGravityValue = _fpsController.Gravity;
            _isCurrentlyEjecting = true;
        }
        float duration = 0.25f; // How long the "Blast" lasts
        float timer = 0f;
        //Physics.IgnoreLayerCollision(gameObject.layer, 12, true);
        float originalGravity = 0f;
        if (_fpsController != null)
        {
            originalGravity = _fpsController.Gravity;
            // Set gravity to a very low value or 0 to allow the "Launch" to work better
            _fpsController.Gravity = -2.0f; // Standard is usually -15.0f
        }
        while (timer < duration)
        {
            // Move the player at the high speed
            characterController.Move(dir * speed * Time.deltaTime);
            timer += Time.deltaTime;
            yield return null;
        }
        _fpsController.Gravity = _originalGravityValue;
        _isCurrentlyEjecting = false;        
        //Physics.IgnoreLayerCollision(gameObject.layer, 12, false);
    }

}
