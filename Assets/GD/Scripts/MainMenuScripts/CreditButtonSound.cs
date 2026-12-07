
using UnityEngine;

public class CreditsButtonSound : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    public void PlayWritingSound()
    {
        if (audioSource != null && audioSource.isActiveAndEnabled)
        {
            audioSource.Play();
        }
    }

    public void StopWritingSound()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }
}
