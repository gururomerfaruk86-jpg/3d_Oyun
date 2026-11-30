using UnityEngine;

// Engeli iki nokta arasında ileri-geri hareket ettirir (Seviye 2-3'te zorluk için).
public class MovingObstacle : MonoBehaviour
{
    public Vector3 moveDirection = new Vector3(4f, 0f, 0f); // Ne kadar uzağa gidecek
    public float speed = 1f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // Mathf.PingPong 0 ile 1 arasında gidip gelen bir değer üretir
        float t = Mathf.PingPong(Time.time * speed, 1f);
        transform.position = startPos + moveDirection * t;
    }
}
