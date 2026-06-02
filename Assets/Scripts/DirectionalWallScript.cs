using UnityEngine;

public class DirectionalWallScript : MonoBehaviour
{
    public enum PhaseDirection { Above, Below, Both }

    [Header("Settings")]
    public PhaseDirection allowedSide;
    [SerializeField] private BoxCollider solidMeshCollider;
    [SerializeField] private float verticalThreshold = 0.5f;
        
    [SerializeField] private float pushForceUP = 5f;
    [SerializeField] private float pushForceDown = 5f;

    private Phaser _activePhaser;
    private Collider _playerCollider;
    private bool _isGhosted = false;
    public bool IsGhosted => _isGhosted;

    public int wallLayer = 7;

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        // Cache references
        if (_playerCollider == null) _playerCollider = other;
        if (_activePhaser == null) _activePhaser = other.GetComponentInParent<Phaser>();

        if (_isGhosted) return;

        if (!_activePhaser.IsPhasing) return;

        Vector3 playerDir = (other.bounds.center - transform.position).normalized;
        float dot = Vector3.Dot(transform.up, playerDir);
        bool isFromSide = Mathf.Abs(dot) < verticalThreshold;
        bool isAbove = dot > 0;

        bool canPhase = isFromSide ||
                        (allowedSide == PhaseDirection.Both) ||
                        (allowedSide == PhaseDirection.Above && isAbove) ||
                        (allowedSide == PhaseDirection.Below && !isAbove);

        if (canPhase)
        {
            StartGhosting();
        }
    }

    private void Update()
    {
        if (!_isGhosted || _activePhaser == null) return;

        if (_activePhaser.IsPhasing)
        {
            if (!IsPlayerPhysicallyInsideTrigger())
            {
                StopGhosting("Left while phasing");
            }
            return;
        }
        if(wallLayer== 10 || wallLayer== 11) //only for red and blue walls
            EjectPlayer();

        // Check if ejection is finished
        if (!IsPlayerInsideSolidMesh())
        {
            StopGhosting("Ejection complete");
        }
    }

    private void EjectPlayer()
    {
        Vector3 pushDir = transform.up; // Default
        bool upDirection = false;
        if (allowedSide == PhaseDirection.Above)
        {
            pushDir = -transform.up;            
        }
        else if (allowedSide == PhaseDirection.Below)
        {
            pushDir = transform.up;
            upDirection = true;
        }
        //else if (allowedSide == PhaseDirection.Both)
        //{
        //    Vector3 playerToCenter = _playerCollider.bounds.center - transform.position;
        //    pushDir = Vector3.Dot(transform.up, playerToCenter) > 0 ? transform.up : -transform.up;
        //}

        CharacterController cc = _activePhaser.GetComponent<CharacterController>();
        float pushForce = (upDirection) ? pushForceUP : pushForceDown;
        if (cc != null && pushForce !=0f)
        {
            cc.Move(pushDir * pushForce * Time.deltaTime);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && _isGhosted)
        {
            // Only stop ghosting if they aren't still stuck inside the mesh
            if (!IsPlayerInsideSolidMesh())
            {
                StopGhosting("Exited trigger");
            }
        }
    }

    private void StartGhosting()
    {
        _isGhosted = true;
        solidMeshCollider.enabled = false;
        //Debug.Log("<color=green>PHASE START</color>");
    }

    private void StopGhosting(string reason)
    {
        _isGhosted = false;
        solidMeshCollider.enabled = true;
        //Debug.Log($"<color=cyan>PHASE END: {reason}</color>");
    }

    private bool IsPlayerInsideSolidMesh()
    {
        if (_playerCollider == null || solidMeshCollider == null) return false;
        // Use the bounds of the trigger itself to check overlap while solidMesh is disabled
        return GetComponent<BoxCollider>().bounds.Intersects(_playerCollider.bounds);
    }

    private bool IsPlayerPhysicallyInsideTrigger()
    {
        // Simple check to see if the player is still within the trigger's area
        return GetComponent<BoxCollider>().bounds.Intersects(_playerCollider.bounds);
    }
}