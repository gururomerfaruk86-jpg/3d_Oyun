using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Topu (Sphere) WASD / yön tuşlarıyla fizik kuvveti uygulayarak hareket ettirir.
// Toplanabilir nesnelere çarpınca skoru artırır, platformdan düşerse seviyeyi yeniden başlatır.
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float speed = 10f;        // Topa uygulanan kuvvetin büyüklüğü
    public float fallLimit = -5f;    // Top bu yüksekliğin altına düşerse seviye yeniden başlar

    private Rigidbody rb;
    private Vector3 movement;        // Klavyeden okunan hareket yönü

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // 1) Klavye girdisini oku (-1 ile 1 arası yatay ve dikey değer)
        float h = 0f, v = 0f;

#if ENABLE_INPUT_SYSTEM
        // Yeni Input System (Unity 6 varsayılanı)
        Keyboard k = Keyboard.current;
        if (k != null)
        {
            if (k.aKey.isPressed || k.leftArrowKey.isPressed)  h -= 1f;
            if (k.dKey.isPressed || k.rightArrowKey.isPressed) h += 1f;
            if (k.sKey.isPressed || k.downArrowKey.isPressed)  v -= 1f;
            if (k.wKey.isPressed || k.upArrowKey.isPressed)    v += 1f;
        }
#else
        // Eski Input Manager
        h = Input.GetAxis("Horizontal");
        v = Input.GetAxis("Vertical");
#endif

        // Y ekseni 0: top yalnızca zemin düzleminde (X-Z) itilir
        movement = new Vector3(h, 0f, v);

        // 2) Düşme kontrolü: platformdan düştüyse seviyeyi baştan başlat
        if (transform.position.y < fallLimit)
        {
            GameManager.Instance.RestartLevel();
        }
    }

    // Fizik işlemleri FixedUpdate içinde yapılır (sabit zaman aralığıyla çalışır)
    void FixedUpdate()
    {
        rb.AddForce(movement * speed);
    }

    // Top, "Is Trigger" işaretli bir collider'ın içine girdiğinde çağrılır
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Pickup"))
        {
            other.gameObject.SetActive(false);   // Nesneyi sahneden gizle
            GameManager.Instance.AddScore();     // Skoru artır, seviye bitti mi kontrol et
        }
    }
}
