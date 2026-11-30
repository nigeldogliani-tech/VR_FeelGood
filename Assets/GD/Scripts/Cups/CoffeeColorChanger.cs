using UnityEngine;

public class CoffeeColorChanger : MonoBehaviour
{
    [Header("Coffee Colors")]
    public Renderer coffeeRenderer;

    public Color americanoColor = new Color(0.20f, 0.08f, 0.03f);
    public Color latteColor = new Color(0.65f, 0.42f, 0.25f);
    public Color milkyCoffeeColor = new Color(0.85f, 0.75f, 0.62f);

    [Header("Milk Progress")]
    public float changeSpeed = 1f;

    private float milkAmount = 0f;

    void Start()
    {
        coffeeRenderer.material.color = americanoColor;
    }

    void Update()
    {
        Color newColor;

        if (milkAmount < 0.5f)
        {
            float t = milkAmount / 0.5f;

            newColor = Color.Lerp(
                americanoColor,
                latteColor,
                t
            );
        }
        else
        {
            float t = (milkAmount - 0.5f) / 0.5f;

            newColor = Color.Lerp(
                latteColor,
                milkyCoffeeColor,
                t
            );
        }

        coffeeRenderer.material.color = newColor;
    }

    public void AddMilk(float amount)
    {
        milkAmount = Mathf.Clamp01(milkAmount + amount * changeSpeed);
    }
}
