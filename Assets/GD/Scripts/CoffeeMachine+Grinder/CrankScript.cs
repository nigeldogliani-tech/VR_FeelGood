using UnityEngine;

public class CrankScript : MonoBehaviour
{
    public HingeJoint CrankJoint;
    public float activationAngle = 350f;

    [SerializeField] private MakeCoffee MakeCoffee;
    [SerializeField] private CrankVRController crankVRController;

    [Header("Son continu de la manivelle")]
    [SerializeField] private AudioSource crankAudioSource;
    [SerializeField] private AudioClip crankSound;
    [SerializeField] private float movementThreshold = 0.05f;
    [SerializeField] private float stopDelay = 0.2f;

    [Header("Sons des tours")]
    [SerializeField] private AudioSource turnAudioSource;
    [SerializeField] private AudioClip firstTurnSound;
    [SerializeField] private AudioClip secondTurnSound;
    [SerializeField] private AudioClip thirdTurnSound;

    [Header("Haptics")]
    [SerializeField] private float hapticAmplitude = 0.3f;
    [SerializeField] private float hapticDuration = 0.08f;
    [SerializeField] private float hapticInterval = 0.12f;

    public float turns;

    private float previousAngle;
    private bool hasPreviousAngle;
    private float totalAngle;
    private float movementTimer;
    private float hapticTimer;

    private bool filterFull;

    void Start()
    {
        if (CrankJoint == null)
        {
            Debug.LogError("CrankJoint non assigné !");
            return;
        }

        if (crankAudioSource != null && crankSound != null)
        {
            crankAudioSource.clip = crankSound;
            crankAudioSource.loop = true;
            crankAudioSource.playOnAwake = false;
        }

        if (turnAudioSource == null)
        {
            Debug.LogError("Turn AudioSource non assigné !");
        }

        if (turnAudioSource == crankAudioSource)
        {
            Debug.LogError("Les AudioSources doivent être différents !");
        }
    }

    void Update()
    {
        if (CrankJoint == null)
            return;

        float currentAngle = CrankJoint.angle;

        if (float.IsNaN(currentAngle))
        {
            hasPreviousAngle = false;
            return;
        }

        if (!hasPreviousAngle)
        {
            previousAngle = currentAngle;
            hasPreviousAngle = true;
        }

        float delta = Mathf.DeltaAngle(previousAngle, currentAngle);
        previousAngle = currentAngle;

        totalAngle += Mathf.Abs(delta);

        // Détection d'un tour complet
        if (totalAngle >= 360f)
        {
            totalAngle -= 360f;

            if (!filterFull &&
                MakeCoffee != null &&
                MakeCoffee.isInPlaced &&
                MakeCoffee.isEmpty)
            {
                turns++;

                Debug.Log("Tour détecté : " + turns);

                // 1. Déclenche le son AVANT toute autre action
                PlayTurnSound();

                // 2. Lance le traitement du café
                MakeCoffee.startGrind(turns);

                // 3. Après le troisième tour, bloque les sons
                // de rotation, mais ne coupe pas le son du tour.
                if (turns >= 3)
                {
                    turns = 3;
                    filterFull = true;

                    Debug.Log("Filtre plein ! Fin des sons de rotation.");

                    if (crankAudioSource != null)
                    {
                        crankAudioSource.Stop();
                    }
                }
            }
        }

        // Détection du mouvement
        if (Mathf.Abs(delta) > movementThreshold)
        {
            movementTimer = stopDelay;

            // Vibrations
            hapticTimer -= Time.deltaTime;

            if (hapticTimer <= 0f)
            {
                if (crankVRController != null)
                {
                    crankVRController.TriggerHaptic(
                        hapticAmplitude,
                        hapticDuration
                    );
                }

                hapticTimer = hapticInterval;
            }

            // Son continu uniquement avant le troisième tour
            if (!filterFull &&
                crankAudioSource != null &&
                crankSound != null &&
                !crankAudioSource.isPlaying)
            {
                crankAudioSource.Play();
            }
        }
        else
        {
            movementTimer -= Time.deltaTime;

            if (movementTimer <= 0f)
            {
                if (crankAudioSource != null &&
                    crankAudioSource.isPlaying)
                {
                    crankAudioSource.Stop();
                }

                hapticTimer = 0f;
            }
        }

        // Sécurité : stoppe le son continu après le troisième tour
        if (filterFull &&
            crankAudioSource != null &&
            crankAudioSource.isPlaying)
        {
            crankAudioSource.Stop();
        }
    }

    private void PlayTurnSound()
    {
        if (turnAudioSource == null)
        {
            Debug.LogError("Turn AudioSource absent !");
            return;
        }

        AudioClip clipToPlay = null;

        switch ((int)turns)
        {
            case 1:
                clipToPlay = firstTurnSound;
                break;

            case 2:
                clipToPlay = secondTurnSound;
                break;

            case 3:
                clipToPlay = thirdTurnSound;
                break;
        }

        if (clipToPlay == null)
        {
            Debug.LogError("Clip audio du tour " + turns + " non assigné !");
            return;
        }

        // On arrête un éventuel son de tour précédent
        turnAudioSource.Stop();

        // On affecte directement le clip
        turnAudioSource.clip = clipToPlay;
        turnAudioSource.loop = false;

        // On lance la lecture
        turnAudioSource.Play();

        Debug.Log("Lecture du son du tour " + turns + " : " + clipToPlay.name);
    }

    private void OnDisable()
    {
        if (crankAudioSource != null)
        {
            crankAudioSource.Stop();
        }

        // On n'arrête volontairement pas turnAudioSource ici.

        hapticTimer = 0f;
        movementTimer = 0f;
    }
}
