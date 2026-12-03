using UnityEngine;

public class CupState : MonoBehaviour
{
    public bool cupIsEmpty = true;
    public bool filledWithMilk = false;

    [Header("Coffee Visual")]
    [SerializeField] private Transform liquidVisual;
    [SerializeField] private float maxFillHeight = 0.1f;

    public GameObject vapeur;
    [SerializeField] private Material steamMaterial;
    private GameObject vapeurVisible;

    // Le diamÃ¨tre du liquide rÃ¨gle la largeur du panache du prefab SmokeEffect.
    public void MontrerVapeur()
    {
        if (!vapeur || !liquidVisual || vapeurVisible) return;
        var surface = liquidVisual.GetComponent<Renderer>();
        var forme = surface.localBounds;
        var point = liquidVisual.TransformPoint(forme.center + Vector3.up * forme.extents.y);
        float diametre = liquidVisual.TransformVector(Vector3.right * forme.size.x).magnitude;
        vapeurVisible = Instantiate(vapeur, point, Quaternion.LookRotation(liquidVisual.up, liquidVisual.forward));
        vapeurVisible.transform.localScale = Vector3.one;
        vapeurVisible.transform.SetParent(transform, true);
        var fumee = vapeurVisible.GetComponent<ParticleSystem>();
        var principal = fumee.main;
        // Les dimensions sont réglées en mètres, indépendamment de l'échelle de la tasse.
        fumee.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        principal.scalingMode = ParticleSystemScalingMode.Shape;
        principal.simulationSpace = ParticleSystemSimulationSpace.World;
        principal.prewarm = false;
        principal.startSize = new ParticleSystem.MinMaxCurve(diametre * .25f, diametre * .65f);
        principal.startSpeed = new ParticleSystem.MinMaxCurve(.045f, .075f);
        principal.startLifetime = new ParticleSystem.MinMaxCurve(1.1f, 1.8f);
        var formeEmission = fumee.shape;
        formeEmission.shapeType = ParticleSystemShapeType.Cone;
        formeEmission.radius = diametre * .16f;
        formeEmission.angle = 12f;
        var taille = fumee.sizeOverLifetime;
        taille.enabled = false;
        var vitesse = fumee.velocityOverLifetime;
        vitesse.enabled = false;
        var couleur = fumee.colorOverLifetime;
        couleur.enabled = true;
        var fondu = new Gradient();
        fondu.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
            new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, .2f), new GradientAlphaKey(0, 1) });
        couleur.color = fondu;
        if (steamMaterial) fumee.GetComponent<ParticleSystemRenderer>().sharedMaterial = steamMaterial;
        principal.startColor = new Color(.95f, .95f, .95f, .42f);
        var emission = fumee.emission;
        emission.rateOverTime = 14f;
        fumee.Play(true);
    }
    private Vector3 initialScale;
    private Vector3 initialPosition;

    private void Awake()
    {
        if (liquidVisual != null)
        {
            initialScale = liquidVisual.localScale;
            initialPosition = liquidVisual.localPosition;

            liquidVisual.localScale = new Vector3(initialScale.x,0f,initialScale.z);
        }
    }

    public void SetFillAmount(float amount)
    {
        amount = Mathf.Clamp01(amount);

        if (liquidVisual == null)
            return;

        liquidVisual.localScale = new Vector3(initialScale.x,initialScale.y * amount,initialScale.z);

        liquidVisual.localPosition = initialPosition+ Vector3.up * (maxFillHeight * amount * 0.5f);
    }

    public void ResetCup()
    {
        cupIsEmpty = true;
        filledWithMilk = false;
        var tasse = GetComponent<InteractableObject>();
        if (tasse)
        {
            tasse.itemID = "Cup";
            tasse.isFinalDrink = false;
        }
        if (vapeurVisible)
        {
            vapeurVisible.SetActive(false);
            Destroy(vapeurVisible);
            vapeurVisible = null;
        }
        SetFillAmount(0f);
    }
}