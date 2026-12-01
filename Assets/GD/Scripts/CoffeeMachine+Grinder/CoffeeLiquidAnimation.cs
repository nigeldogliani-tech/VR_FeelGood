using UnityEngine;
using System.Collections;

public class CoffeeLiquidAnimation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CupState cupState;
    [SerializeField] private Transform coffeeLiquid;

    [Header("Coffee Level")]
    [SerializeField] private float bottomY = 0.02f;
    [SerializeField] private float emptyHeight = 0.002f;
    [SerializeField] private float fullHeight = 0.05f;
    [SerializeField] private float fillDuration = 4f;

    private bool isFilling = false;

    private void Start()
    {
        if (cupState == null)
            cupState = GetComponent<CupState>();

        coffeeLiquid.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (cupState != null && !cupState.cupIsEmpty && !isFilling)
        {
            StartCoroutine(FillCup());
        }
    }

    private IEnumerator FillCup()
    {
        isFilling = true;
        coffeeLiquid.gameObject.SetActive(true);

        float elapsed = 0f;

        while (elapsed < fillDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / fillDuration);

            float height = Mathf.Lerp(
                emptyHeight,
                fullHeight,
                progress
            );

            Vector3 scale = coffeeLiquid.localScale;
            scale.y = height;
            coffeeLiquid.localScale = scale;

            Vector3 position = coffeeLiquid.localPosition;
            position.y = bottomY + height;
            coffeeLiquid.localPosition = position;

            yield return null;
        }

        Vector3 finalScale = coffeeLiquid.localScale;
        finalScale.y = fullHeight;
        coffeeLiquid.localScale = finalScale;

        Vector3 finalPosition = coffeeLiquid.localPosition;
        finalPosition.y = bottomY + fullHeight;
        coffeeLiquid.localPosition = finalPosition;
    }
}
