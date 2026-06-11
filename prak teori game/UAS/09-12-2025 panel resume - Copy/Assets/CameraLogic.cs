using UnityEngine;

public class CameraLogic : MonoBehaviour
{
    [Header("References")]
    public Transform Player;
    public Transform ViewPoint;   // Pivot (empty object di belakang kepala player)

    [Header("Camera Settings")]
    public float mouseSensitivity = 200f;
    public float maxDistance = 3f;
    public float minDistance = 0.4f;
    public float smoothCollision = 10f;

    float rotX, rotY;
    float currentDistance;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        currentDistance = maxDistance;
    }

    void LateUpdate()
    {
        RotateCamera();
        HandleCameraCollision();
    }

    // ------------------------------------------------
    // ROTASI KAMERA (mouse)
    // ------------------------------------------------
    void RotateCamera()
    {
        float mouseX = Input.GetAxisRaw("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxisRaw("Mouse Y") * mouseSensitivity * Time.deltaTime;

        rotY += mouseX;
        rotX -= mouseY;
        rotX = Mathf.Clamp(rotX, -35f, 60f);

        // Rotasi ViewPoint, bukan kamera langsung
        ViewPoint.rotation = Quaternion.Euler(rotX, rotY, 0f);
    }

    // ------------------------------------------------
    // ANTI TEMBUS TEMBOK + ANTI GETAR
    // ------------------------------------------------
    void HandleCameraCollision()
    {
        Vector3 dir = -ViewPoint.forward;  // selalu ambil arah mundur pivot
        Vector3 desiredPos = ViewPoint.position + dir * maxDistance;

        // spherecast untuk hasil paling stabil
        if (Physics.SphereCast(ViewPoint.position, 0.2f, dir, out RaycastHit hit, maxDistance))
        {
            currentDistance = Mathf.Clamp(hit.distance, minDistance, maxDistance);
        }
        else
        {
            currentDistance = maxDistance;
        }

        Vector3 finalPos = ViewPoint.position + dir * currentDistance;

        // smooth movement
        transform.position = Vector3.Lerp(transform.position, finalPos, Time.deltaTime * smoothCollision);

        transform.LookAt(ViewPoint);
    }
}
