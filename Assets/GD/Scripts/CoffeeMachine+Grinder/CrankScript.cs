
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
    private bool wasReady;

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
    }

    void Update()
    {
        if (CrankJoint == null || MakeCoffee == null)
            return;

        // Vérifie si un filtre vide est prêt
        bool ready = MakeCoffee.isInPlaced && MakeCoffee.isEmpty;

        // Détecte l'arrivée d'un nouveau filtre vide
        if (ready && !wasReady)
        {
            turns = 0;
            filterFull = false;
            totalAngle = 0f;

            Debug.Log("Nouveau filtre vide : manivelle réinitialisée !");
        }

        wasReady = ready;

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

            if (!filterFull && ready)
            {
                turns++;

                Debug.Log("Tour détecté : " + turns);

                PlayTurnSound();

                MakeCoffee.startGrind(turns);

                // Filtre plein après 3 tours
                if (turns >= 3)
                {
                    turns = 3;
                    filterFull = true;

                    Debug.Log("Filtre plein !");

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

            // Son continu uniquement si le filtre n'est pas plein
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

        // Sécurité : stoppe le son continu si le filtre est plein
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
            return;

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

        if (clipToPlay != null)
        {
            turnAudioSource.Stop();
            turnAudioSource.clip = clipToPlay;
            turnAudioSource.loop = false;
            turnAudioSource.Play();

            Debug.Log("Son du tour " + turns + " déclenché !");
        }
        else
        {
            Debug.LogWarning("Son du tour " + turns + " non assigné !");
        }
    }

    private void OnDisable()
    {
        if (crankAudioSource != null)
        {
            crankAudioSource.Stop();
        }

        hapticTimer = 0f;
        movementTimer = 0f;
    }


    public void ResetCrank()
    {
        turns = 0;
        filterFull = false;
        totalAngle = 0f;
        movementTimer = 0f;
        hapticTimer = 0f;

        if (crankAudioSource != null)
        {
            crankAudioSource.Stop();
        }

        Debug.Log("Manivelle réinitialisée pour un nouveau filtre.");
    }

}
