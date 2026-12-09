using UnityEngine;
using System.Collections;

[System.Serializable]
public class DrinkBubbleIcon
{
    public string drinkID;
    public Sprite drinkSprite;
}

public class CustomerInteraction : MonoBehaviour
{
    [Header("Bubble")]
    [SerializeField] private SpriteRenderer bubbleBackgroundRenderer;
    [SerializeField] private SpriteRenderer drinkIconRenderer;

    [SerializeField] private Color receivedDrinkColor = Color.green;
    [SerializeField] private Color wrongDrinkColor = Color.red;
    [SerializeField] private float wrongDrinkDuration = 3f;

    private Color originalBubbleColor;
    private Coroutine wrongDrinkCoroutine;

    [Header("Drink Icons")]
    [SerializeField] private DrinkBubbleIcon[] drinkIcons;

    [Header("Consumption Controller")]
    [SerializeField] private CustomerConsumptionController consumptionController;

    private bool drinkReceived;

    private void Awake()
    {
        if (consumptionController == null)
            consumptionController = GetComponentInChildren<CustomerConsumptionController>(true); // il est sur un enfant du prefab

        if (bubbleBackgroundRenderer != null)
            originalBubbleColor = bubbleBackgroundRenderer.color;
    }

    public void SetDrinkBubble(string drinkID)
    {
        if (drinkIconRenderer == null)
        {
            Debug.LogWarning("Bubble SpriteRenderer manquant !");
            return;
        }

        foreach (DrinkBubbleIcon icon in drinkIcons)
        {
            if (icon.drinkID == drinkID)
            {
                drinkIconRenderer.sprite = icon.drinkSprite;
                return;
            }
        }

        Debug.LogWarning("Sprite non trouvé pour : " + drinkID);
    }

    public void ShowWrongDrinkFeedback()
    {
        if (drinkReceived || bubbleBackgroundRenderer == null)
            return;

        if (wrongDrinkCoroutine != null)
            StopCoroutine(wrongDrinkCoroutine);

        wrongDrinkCoroutine = StartCoroutine(WrongDrinkRoutine());
    }

    private IEnumerator WrongDrinkRoutine()
    {
        bubbleBackgroundRenderer.color = wrongDrinkColor;

        yield return new WaitForSeconds(wrongDrinkDuration);

        if (!drinkReceived)
            bubbleBackgroundRenderer.color = originalBubbleColor;

        wrongDrinkCoroutine = null;
    }

    public bool ReceiveDrink(
        GameObject drinkVisual,
        Transform tableSpawnPoint,
        CustomerTableSpawnManager tableManager,
        int tableIndex)
    {
        if (drinkReceived || consumptionController == null)
            return false;

        // Démarre la consommation uniquement si tout est valide.
        bool started = consumptionController.BeginConsumption(
            drinkVisual,
            tableSpawnPoint,
            tableManager,
            tableIndex
        );

        if (!started)
            return false;

        drinkReceived = true;

        if (wrongDrinkCoroutine != null)
        {
            StopCoroutine(wrongDrinkCoroutine);
            wrongDrinkCoroutine = null;
        }

        if (bubbleBackgroundRenderer != null)
            bubbleBackgroundRenderer.color = receivedDrinkColor;

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.AddPoint();

        Debug.Log("Boisson reçue par le client !");

        return true;
    }
}
