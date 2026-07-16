using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int maxLives = 3;
    public Transform spawnPoint;
    public TextMeshProUGUI livesText;
    public AudioClip takeDamageSound;

    private AudioSource audioSource;

    public int currentLives;

    void Start()
    {
        currentLives = maxLives;
        audioSource = GetComponent<AudioSource>();
        UpdateLivesText();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Hazard"))
        {
            TakeDamage();
        }
    }

    private void TakeDamage()
    {
        currentLives--;
        audioSource.PlayOneShot(takeDamageSound);
        UpdateLivesText();

        if (currentLives <=0)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }

        Respawn();
    }

    private void Respawn()
    {
        transform.position = spawnPoint.position;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void UpdateLivesText()
    {
        livesText.text = "VIDAS: " + currentLives;
    }

}
