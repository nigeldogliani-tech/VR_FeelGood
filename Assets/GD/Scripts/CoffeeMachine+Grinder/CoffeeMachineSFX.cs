using UnityEngine;

public class CoffeeMachineSFX : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    public float SoundDuration
    {
        get
        {
            if (audioSource == null || audioSource.clip == null)
            {
                return 6f;
            }
            return audioSource.clip.length / Mathf.Abs(audioSource.pitch);
        }
    }
    public void PlaySoundMachine()
    {
        if (audioSource != null)
        {
            audioSource.Play();
        }
    }
}
