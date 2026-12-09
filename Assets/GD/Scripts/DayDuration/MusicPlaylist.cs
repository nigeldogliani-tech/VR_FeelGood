
using UnityEngine;
using System.Collections;

public class MusicPlaylist : MonoBehaviour
{
    public AudioSource musicSource;
    public AudioClip[] playlist;

    private int currentTrack = 0;

    void Start()
    {
        StartCoroutine(PlayPlaylist());
    }

    IEnumerator PlayPlaylist()
    {
        while (true)
        {
            musicSource.clip = playlist[currentTrack];
            musicSource.loop = false;
            musicSource.Play();

            while (musicSource.isPlaying)
            {
                yield return null;
            }

            // Wait 3 seconds before the next track
            yield return new WaitForSeconds(3f);

            currentTrack++;

            if (currentTrack >= playlist.Length)
            {
                currentTrack = 0;
            }
        }
    }
}
