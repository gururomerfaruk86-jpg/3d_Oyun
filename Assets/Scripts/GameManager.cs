using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// Skoru tutar, ekrana yazar, seviyedeki tüm nesneler toplanınca sonraki sahneye geçer.
// Son seviye bitince "Oyunu Tamamladınız!" mesajını gösterir.
// Her seviye sahnesinde BİR tane GameManager bulunmalıdır.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;      // Diğer scriptlerin kolayca erişmesi için (Singleton)

    public TextMeshProUGUI scoreText;        // Sol üstteki skor yazısı
    public TextMeshProUGUI messageText;      // Ortadaki mesaj yazısı
    public int pointsPerPickup = 10;         // Her nesnenin puanı
    public float nextLevelDelay = 1.5f;      // Sonraki seviyeye geçmeden önce bekleme süresi

    // static değişkenler sahne değişse de değerini korur -> skor seviyeler arası taşınır
    private static int totalScore = 0;
    private static int levelStartScore = 0;  // Seviyeye başlarken sahip olunan skor

    private int remaining;                   // Bu seviyede kalan nesne sayısı
    private bool levelFinished = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // İlk seviyeye girildiğinde skoru sıfırla
        if (SceneManager.GetActiveScene().buildIndex == 0)
            totalScore = 0;

        levelStartScore = totalScore;

        // Sahnedeki "Pickup" etiketli nesneleri say
        remaining = GameObject.FindGameObjectsWithTag("Pickup").Length;

        if (messageText != null) messageText.text = "";
        UpdateUI();
    }

    public void AddScore()
    {
        if (levelFinished) return;

        totalScore += pointsPerPickup;
        remaining--;
        UpdateUI();

        if (remaining <= 0)
        {
            levelFinished = true;
            int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;

            if (nextIndex < SceneManager.sceneCountInBuildSettings)
            {
                // Başka seviye var -> kısa bir mesaj göster ve geç
                messageText.text = "Seviye Tamamlandı!";
                StartCoroutine(LoadLevelAfterDelay(nextIndex));
            }
            else
            {
                // Son seviyeydi -> oyun bitti
                messageText.text = "Oyunu Tamamladınız!";
                Time.timeScale = 0f;   // Oyunu dondur
            }
        }
    }

    // Platformdan düşünce çağrılır: skoru seviye başındaki değere döndürür ve sahneyi yeniden yükler
    public void RestartLevel()
    {
        totalScore = levelStartScore;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    IEnumerator LoadLevelAfterDelay(int index)
    {
        yield return new WaitForSeconds(nextLevelDelay);
        SceneManager.LoadScene(index);
    }

    void UpdateUI()
    {
        int level = SceneManager.GetActiveScene().buildIndex + 1;
        scoreText.text = "Skor: " + totalScore + "   Seviye: " + level + "   Kalan: " + remaining;
    }
}
