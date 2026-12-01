using UnityEngine;

public class CupState : MonoBehaviour
{
    public bool cupIsEmpty = true;
    public bool filledWithMilk = false;

    [Header("Coffee Visual")]
    [SerializeField] private Transform liquidVisual;
    [SerializeField] private float maxFillHeight = 0.1f;

    private Vector3 initialScale;
    private Vector3 initialPosition;

    private void Awake()
    {
        if (liquidVisual != null)
        {
            initialScale = liquidVisual.localScale;
            initialPosition = liquidVisual.localPosition;

            liquidVisual.localScale = new Vector3(
                initialScale.x,
                0f,
                initialScale.z
            );
        }
    }

    public void SetFillAmount(float amount)
    {
        amount = Mathf.Clamp01(amount);

        if (liquidVisual == null)
            return;

        liquidVisual.localScale = new Vector3(
            initialScale.x,
            initialScale.y * amount,
            initialScale.z
        );

        liquidVisual.localPosition = initialPosition
            + Vector3.up * (maxFillHeight * amount * 0.5f);
    }

    public void ResetCup()
    {
        cupIsEmpty = true;
        SetFillAmount(0f);
    }
}