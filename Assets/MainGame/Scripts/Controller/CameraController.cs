using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform cameraTarget;
    [SerializeField] private Vector3 offset;
    [SerializeField] private float xMin, xMax, yMin, yMax;

    void Start()
    {
        offset = transform.position - cameraTarget.position;
    }

    void LateUpdate()
    {
        if (cameraTarget == null) return;

        Vector3 newPos = cameraTarget.position + offset;

        float clampX = Mathf.Clamp(newPos.x, xMin, xMax);
        float clampY = Mathf.Clamp(newPos.y, yMin, yMax);

        transform.position = new Vector3(clampX, clampY, newPos.z);
    }
}
