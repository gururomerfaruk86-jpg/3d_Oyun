using UnityEngine;

// Toplanabilir nesneleri kendi etrafında döndürür (görsel efekt).
public class Rotator : MonoBehaviour
{
    public Vector3 rotationSpeed = new Vector3(15f, 30f, 45f);

    void Update()
    {
        // Time.deltaTime ile çarpınca dönüş hızı FPS'ten bağımsız olur
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}
