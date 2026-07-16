using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RabbitHole : MonoBehaviour
{
    public Transform holeMask;
    public float closedScale = 0.3f;
    public float openScale = 1.3f;

    public float openDuration = 0.4f;
    public float pullDuration = 0.8f;
    public float closeDuration = 0.4f;
    public AudioClip openSound;
    public AudioSource backgroundMusic;
    public string nextSceneName;

    private bool isActive = false;
    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isActive)
        {
            return;
        }

        if (collision.CompareTag("Player"))
        {
            isActive = true;
            StartCoroutine(EnterRabbitHole(collision.transform));
        }
    }

    private IEnumerator EnterRabbitHole(Transform player)
    {
        backgroundMusic.Stop();
        audioSource.PlayOneShot(openSound);
        yield return ChangeHoleScale(openScale, openDuration);

        Vector3 playerStartPosition = player.position;
        Vector3 playerStartScale = player.localScale;

        float elapsedTime = 0f;

        while (elapsedTime < pullDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / pullDuration;

            player.position = Vector3.Lerp(
                playerStartPosition,
                transform.position,
                progress
            );

            player.localScale = Vector3.Lerp(
                playerStartScale,
                Vector3.zero,
                progress
            );

            yield return null;
        }

        player.gameObject.SetActive(false);

        yield return ChangeHoleScale(closedScale, closeDuration);

        SceneManager.LoadScene(nextSceneName);
    }

    private IEnumerator ChangeHoleScale(float targetScale, float duration)
    {
        Vector3 startScale = holeMask.localScale;
        Vector3 target = new Vector3(targetScale, targetScale, 1f);

        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;

            holeMask.localScale = Vector3.Lerp(
                startScale,
                target,
                elapsedTime / duration
            );

            yield return null;
        }

        holeMask.localScale = target;
    }
}