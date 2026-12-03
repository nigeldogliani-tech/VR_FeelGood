using UnityEngine;

public class CupState : MonoBehaviour
{
    public bool cupIsEmpty = true;
    public bool filledWithMilk = false;

    [Header("Coffee Visual")]
    [SerializeField] private Transform liquidVisual;
    [SerializeField] private float maxFillHeight = 0.1f;

    public GameObject vapeur;
    private GameObject vapeurVisible;

    // Le diamètre du liquide règle la largeur du panache du prefab SmokeEffect.
    public void MontrerVapeur()
    {
        if (!vapeur || !liquidVisual || vapeurVisible) return;
        var surface = liquidVisual.GetComponent<Renderer>();
        var forme = surface.localBounds;
        var point = liquidVisual.TransformPoint(forme.center + Vector3.up * forme.extents.y);
        float diametre = liquidVisual.TransformVector(Vector3.right * forme.size.x).magnitude;
        vapeurVisible = Instantiate(vapeur, point, Quaternion.LookRotation(liquidVisual.up, liquidVisual.forward));
        vapeurVisible.transform.localScale = Vector3.one * (diametre * .10f);
        vapeurVisible.transform.SetParent(transform, true);
        var fumee = vapeurVisible.GetComponent<ParticleSystem>();
        var principal = fumee.main;
        principal.scalingMode = ParticleSystemScalingMode.Hierarchy;
        principal.startColor = new Color(.95f, .95f, .95f, .42f);
        var emission = fumee.emission;
        emission.rateOverTime = 9f;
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
        if (vapeurVisible) Destroy(vapeurVisible);
        SetFillAmount(0f);
    }
}