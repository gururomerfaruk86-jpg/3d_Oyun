using UnityEngine;

// Kamera, oyun başındaki mesafeyi (offset) koruyarak topu takip eder.
public class CameraController : MonoBehaviour
{
    public Transform player;     // Inspector'dan topu sürükleyin
    private Vector3 offset;      // Kamera ile top arasındaki sabit fark

    void Start()
    {
        offset = transform.position - player.position;
    }

    // LateUpdate, top hareket ettikten SONRA çalışır -> titreme olmaz
    void LateUpdate()
    {
        transform.position = player.position + offset;
    }
}
