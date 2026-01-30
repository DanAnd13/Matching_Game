using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoardWorldPlacement : MonoBehaviour
{
    [Header("Placement")]
    [SerializeField] private bool facePlayer = true;

    [Header("References")]
    [SerializeField] private Transform playerCamera;

    private bool _placed;
    private float _distance;

    private const float VERTICAL_OFFSET = -0.2f;

    private void Start()
    {
        //TryPlace();
    }

    private void OnEnable()
    {
        _placed = false;
        TryPlace();
    }

    public void GetPlacement(float distance)
    {
        _distance = distance;
        _placed = false;
        TryPlace();
    }

    public void TryPlace()
    {
        if (_placed) return;

        if (playerCamera == null)
            playerCamera = Camera.main?.transform;

        if (playerCamera == null)
        {
            Debug.LogWarning("BoardWorldPlacement: Player camera not found");
            return;
        }

        Vector3 forward = playerCamera.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 targetPosition = playerCamera.position + forward * _distance + Vector3.up * VERTICAL_OFFSET;

        transform.position = targetPosition;

        if (facePlayer)
        {
            Vector3 lookDir = transform.position - playerCamera.position;
            lookDir.y = 0f;
            lookDir.z *= -1;

            if (lookDir.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(lookDir);
        }

        _placed = true;
    }
}
