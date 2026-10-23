using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Camera Settings")]
    public float smoothSpeed = 5f;

    [Header("Camera Bounds")]
    public float minX = -10f;
    public float maxX = 10f;

    private Camera cam;

    private void Start()
    {
        cam = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 targetPosition = transform.position;

        // Kamera folgt dem Player
        targetPosition.x = target.position.x;

        // Kamera darf nicht über die Grenzen hinaus
        float cameraHalfWidth = cam.orthographicSize * cam.aspect;

        float minCameraX = minX + cameraHalfWidth;
        float maxCameraX = maxX - cameraHalfWidth;

        targetPosition.x = Mathf.Clamp(
            targetPosition.x,
            minCameraX,
            maxCameraX
        );

        // Kamera weich bewegen
        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );
    }
}
