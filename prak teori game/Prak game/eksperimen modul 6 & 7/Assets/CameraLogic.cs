using UnityEngine;

public class CameraLogic : MonoBehaviour
{
    public Transform Player;
    public Transform ViewPoint;
    public Transform AIMViewPoint;
    public float RotationSpeed;

    public GameObject TPSCamera;
    public GameObject AIMCamera;
    public GameObject crosshair;   // Tambahan untuk crosshair

    bool TPSMode = true;
    bool AIMMode = false;

    void Start()
    {
        // Kunci cursor di tengah layar
        Cursor.lockState = CursorLockMode.Locked;
        // Pastikan crosshair mati di awal
        crosshair.SetActive(false);
    }

    void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        // Hitung arah pandang untuk TPS
        Vector3 viewDir = Player.position - new Vector3(transform.position.x, Player.position.y, transform.position.z);
        ViewPoint.forward = viewDir.normalized;

        if (TPSMode)
        {
            Vector3 inputDir = ViewPoint.forward * verticalInput + ViewPoint.right * horizontalInput;

            if (inputDir != Vector3.zero)
            {
                Player.forward = Vector3.Slerp(Player.forward, inputDir.normalized, Time.deltaTime * RotationSpeed);
            }
        }
        else if (AIMMode)
        {
            Vector3 dirToCombatLookAt = AIMViewPoint.position - new Vector3(transform.position.x, AIMViewPoint.position.y, transform.position.z);
            AIMViewPoint.forward = dirToCombatLookAt.normalized;

            Player.forward = Vector3.Slerp(Player.forward, dirToCombatLookAt.normalized, Time.deltaTime * RotationSpeed);
        }
    }

    // Fungsi untuk mengganti mode kamera
    public void CameraModeChanger(bool TPS, bool AIM)
    {
        TPSMode = TPS;
        AIMMode = AIM;

        TPSCamera.SetActive(TPS);
        AIMCamera.SetActive(AIM);

        // Tambahan sesuai modul: atur crosshair
        if (TPS)
        {
           TPSCamera.SetActive(true);
           AIMCamera.SetActive(false);
           crosshair.SetActive(false);
        }
        else if (AIM)
        {
            TPSCamera.SetActive(false);
           AIMCamera.SetActive(true);
           crosshair.SetActive(true);
        }
    }
}
