using UnityEngine;

public class PlaySoundOnPlayerEnter : MonoBehaviour
{
    [Header("Détection du joueur")]
    [SerializeField] private string playerTag = "Playerr";

    [Header("Son à jouer")]
    [SerializeField] private AudioClip soundToPlay;
    [SerializeField] private AudioSource audioSource;

    private bool hasPlayed = false;

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasPlayed)
            return;

        if (!other.CompareTag(playerTag))
            return;

        if (soundToPlay == null)
        {
            Debug.LogWarning("Aucun son assigné sur " + gameObject.name);
            return;
        }

        hasPlayed = true;
        audioSource.PlayOneShot(soundToPlay);
    }
}
