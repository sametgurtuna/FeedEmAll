using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;       // Takip edilecek obje (Player)
    public float smoothSpeed = 0.125f; // Yumuşak takip hızı
    public Vector3 offset;         // Kamerayla oyuncu arasındaki mesafe

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        desiredPosition.z = -10f; // 2D sabit z

        // Pürüzsüz Lerp
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
    }
}
