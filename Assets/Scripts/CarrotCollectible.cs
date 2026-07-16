using UnityEngine;

public class CarrotCollectible : MonoBehaviour
{
    private GameManager gameManager;
    public AudioClip collectSound;
    public GameObject sparklePrefab;
    private AudioSource audioSource;

    void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            gameManager.AddCarrot();

            Instantiate(sparklePrefab, transform.position, Quaternion.identity);
            
            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<Collider2D>().enabled = false;
            
            audioSource.PlayOneShot(collectSound);
            Destroy(gameObject, collectSound.length);
        }
    }
}