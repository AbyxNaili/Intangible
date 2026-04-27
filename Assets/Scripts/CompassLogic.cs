using UnityEngine;
using UnityEngine.UI;

public class CompassLogic : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private Transform _playerTransform;

    private Vector3 _newRotation = Vector3.zero;

    private void Update()
    {
        if (PauseManager.isPaused) return;
        if (_playerTransform == null)
        {
            Debug.Log("No player reference for the compass");
            return;
        }

        float playerYHeading = _playerTransform.eulerAngles.y+90f;

        _newRotation.z = playerYHeading;

        transform.localRotation = Quaternion.Euler(_newRotation);
    }
}