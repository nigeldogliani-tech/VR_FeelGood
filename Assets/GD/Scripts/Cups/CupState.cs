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

    // Place le modele Blender sur le liquide et le fait suivre par la tasse.
    public void MontrerVapeur()
    {
        if (!vapeur || !liquidVisual || vapeurVisible) return;
        var surface = liquidVisual.GetComponent<Renderer>().bounds;
        var point = surface.center + transform.up * surface.extents.y;
        vapeurVisible = Instantiate(vapeur, point, transform.rotation);
        vapeurVisible.transform.SetParent(transform, true);
    }
    // Une légère oscillation donne du mouvement aux filets de vapeur Blender.
    private void LateUpdate()
    {
        if (vapeurVisible)
            vapeurVisible.transform.localRotation = Quaternion.Euler(0f, 0f, 6f * Mathf.Sin(Time.time * 2f));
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