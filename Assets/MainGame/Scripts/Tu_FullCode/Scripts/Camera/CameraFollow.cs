using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Vector3 offset = new Vector3(0, 5, -8); // vị trí lệch so với Player
    [SerializeField] private float smoothTime = 0.25f; // thời gian làm mượt

    private Vector3 velocity = Vector3.zero;

    private void LateUpdate()
    {
        Transform target = GameManagers.Instance.Player.transform;
        // Vị trí mong muốn của camera
        Vector3 desiredPosition = target.position + offset;

        // Làm mượt di chuyển
        Vector3 smoothedPosition = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothTime);

        transform.position = smoothedPosition;

        // Nhìn về Player
        transform.LookAt(target);
    }
}
