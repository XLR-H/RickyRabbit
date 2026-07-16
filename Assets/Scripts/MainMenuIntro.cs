using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;


public class MainMenuIntro : MonoBehaviour
{
    public CanvasGroup studioText;
    public AudioClip studioSound;
    public AudioSource menuMusic;

    public float visibleTime = 1.5f;
    public float fadeOutDuration = 1f;
    public CanvasGroup mainMenuPanel;
    public float menuFadeInDuration = 1f;
    public GameObject firstSelectedButton;
    public GameObject firstSelectedOptionsButton;
    public CanvasGroup optionsPanel;


    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        StartCoroutine(PlayStudioIntro());
    }

    private IEnumerator PlayStudioIntro()
    {
        studioText.alpha = 1f;

        audioSource.PlayOneShot(studioSound);

        yield return new WaitForSeconds(visibleTime);

        float elapsedTime = 0f;

        while (elapsedTime < fadeOutDuration)
        {
            elapsedTime += Time.deltaTime;

            studioText.alpha = Mathf.Lerp(
                1f,
                0f,
                elapsedTime / fadeOutDuration
            );

            yield return null;
        }

        studioText.alpha = 0f;

        mainMenuPanel.interactable = true;
        mainMenuPanel.blocksRaycasts = true;

        elapsedTime = 0f;

        while (elapsedTime < menuFadeInDuration)
        {
            elapsedTime += Time.deltaTime;

            mainMenuPanel.alpha = Mathf.Lerp(
                0f,
                1f,
                elapsedTime / menuFadeInDuration
            );

            yield return null;
        }
        mainMenuPanel.alpha = 1f;
        menuMusic.Play();
        EventSystem.current.SetSelectedGameObject(firstSelectedButton);
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Level01");
    }

    public void OpenOptions()
    {
        mainMenuPanel.alpha = 0f;
        mainMenuPanel.interactable = false;
        mainMenuPanel.blocksRaycasts = false;

        optionsPanel.alpha = 1f;
        optionsPanel.interactable = true;
        optionsPanel.blocksRaycasts = true;

        EventSystem.current.SetSelectedGameObject(firstSelectedOptionsButton);
    }

    public void CloseOptions()
    {
        optionsPanel.alpha = 0f;
        optionsPanel.interactable = false;
        optionsPanel.blocksRaycasts = false;

        mainMenuPanel.alpha = 1f;
        mainMenuPanel.interactable = true;
        mainMenuPanel.blocksRaycasts = true;

        EventSystem.current.SetSelectedGameObject(firstSelectedButton);
    }

    public void ExitGame()
    {
        Application.Quit();

        Debug.Log("Jogo encerrado.");
    }



}