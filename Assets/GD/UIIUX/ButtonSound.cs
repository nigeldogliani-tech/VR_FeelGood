
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.Events;

public class ButtonSound : MonoBehaviour, IPointerEnterHandler
{
    [Header("Audio Settings")]
    public AudioSource audioSource;

    [Header("Button Sounds")]
    public AudioClip hoverSound;
    public AudioClip clickSound;

    [Header("Credits Writing Sound")]
    public CreditsButtonSound creditsSound;
    public bool playWritingSoundOnClick = false;

    [Header("Button Action")]
    public Button button;
    public UnityEvent actionAfterSound;

    private bool isPlaying = false;

    private void Awake()
    {
        if (button == null)
            button = GetComponent<Button>();

        if (button != null)
            button.onClick.AddListener(PlayClickSound);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (audioSource != null && hoverSound != null)
            audioSource.PlayOneShot(hoverSound);
    }

    public void PlayClickSound()
    {
        if (isPlaying)
            return;

        if (playWritingSoundOnClick && creditsSound != null)
            creditsSound.PlayWritingSound();

        StartCoroutine(PlaySoundThenAction());
    }

    private IEnumerator PlaySoundThenAction()
    {
        isPlaying = true;

        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
            yield return new WaitForSeconds(clickSound.length);
        }

        actionAfterSound.Invoke();

        isPlaying = false;
    }
}
