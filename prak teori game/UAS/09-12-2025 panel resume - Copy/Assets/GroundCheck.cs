using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    public bool isGrounded;   // status apakah menyentuh ground

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ground"))  // pastikan ground diberi tag "Ground"
        {
            isGrounded = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}
    