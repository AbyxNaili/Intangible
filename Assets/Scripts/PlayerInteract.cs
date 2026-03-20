using UnityEngine;
using StarterAssets;
using System.Collections;

public class PlayerInteractor : MonoBehaviour
{
    [Header("Settings")]
    public Camera playerCamera;
    public float interactRange = 3f;
    public LayerMask interactLayer;
    public float teleportDelay = 1.0f;

    private StarterAssetsInputs _input;
    private CharacterController _characterController;

    void Start()
    {
        _input = GetComponent<StarterAssetsInputs>();
        _characterController = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (_input.interact)
        {
            TryInteract();
            _input.interact = false;
        }
    }

    void TryInteract()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactRange, interactLayer))
        {
            Interactable target = hit.collider.GetComponent<Interactable>();

            if (target != null)
            {
                target.Interact();


                StartCoroutine(TeleportRoutine());
            }
        }
    }



    IEnumerator TeleportRoutine()
    {
        yield return new WaitForSeconds(teleportDelay);

        if (_characterController != null)
        {
            _characterController.enabled = false;
        }

        transform.position = new Vector3(0, 0, 0);

        if (_characterController != null)
        {
            _characterController.enabled = true;
        }
    }
}