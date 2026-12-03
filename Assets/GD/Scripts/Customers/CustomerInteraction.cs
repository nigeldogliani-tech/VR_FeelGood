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
    private Color originalBubbleColor;//revenir couleur de base
    private Coroutine wrongDrinkCoroutine;

    [Header("Drink Icons")]
    [SerializeField] private DrinkBubbleIcon[] drinkIcons;

    [Header("Consumption Time")]
    [SerializeField] private float minConsumptionTime = 3f;
    [SerializeField] private float maxConsumptionTime = 8f;

    [Header("Consumption Sounds")]
    [SerializeField] private AudioSource consumptionAudioSource;
    [SerializeField] private AudioClip[] consumptionSounds;
    [SerializeField] private float soundDelay = 1.5f;

    private Customer customer;
    private bool drinkReceived;
    private GameObject boissonServie;

    private void Awake()
    {
        customer = GetComponent<Customer>();
        if(consumptionAudioSource == null)
        {
            consumptionAudioSource = GetComponent<AudioSource>();
        }

        if (bubbleBackgroundRenderer != null)
        {
            originalBubbleColor = bubbleBackgroundRenderer.color;
        }
    }

    public void SetDrinkBubble(string drinkID)//sprite boisson demandée dans la bulle 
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
        {
            return;
        }
        if (wrongDrinkCoroutine != null)
        {
            StopCoroutine(wrongDrinkCoroutine);
        }
        wrongDrinkCoroutine = StartCoroutine(WrongDrinkRoutine());
    }

    private IEnumerator WrongDrinkRoutine()
    {
        bubbleBackgroundRenderer.color = wrongDrinkColor;
        yield return new WaitForSeconds(wrongDrinkDuration);
        if (!drinkReceived)
        {
            bubbleBackgroundRenderer.color = originalBubbleColor;
        }
        wrongDrinkCoroutine = null;
    }

    public bool ReceiveDrink(GameObject drinkVisual) 
    {
        if (drinkReceived)
        {
            return false;
        }
        drinkReceived = true;

        if (bubbleBackgroundRenderer != null)// La bulle devient verte
        {
            bubbleBackgroundRenderer.color = receivedDrinkColor;
        }
        // Le client garde la tasse sur le comptoir pendant qu'il boit.
        boissonServie = drinkVisual;
        if (boissonServie && boissonServie.TryGetComponent(out InteractableObject tasse))
            tasse.interactionLayers = 0;
        
        if (ScoreManager.Instance != null)// Le score augmente à la réception
        {
            ScoreManager.Instance.AddPoint();
        }
        
        StartCoroutine(ConsumptionRoutine());

        return true;
    }

    private IEnumerator ConsumptionRoutine()
    {
        float consumptionTime = Random.Range(minConsumptionTime, maxConsumptionTime);

        Debug.Log("Le client consomme pendant : " + consumptionTime + " secondes");

        float actualDelay = Mathf.Min(soundDelay, consumptionTime);// Attend un peu avant de jouer le son
        yield return new WaitForSeconds(actualDelay);

        AudioClip selectedSound = null;

        if (consumptionSounds != null && consumptionSounds.Length > 0)
        {
            selectedSound = consumptionSounds[Random.Range(0, consumptionSounds.Length)];
        }

        float remainingTime = consumptionTime - actualDelay;

        if (selectedSound != null && consumptionAudioSource != null)
        {
            consumptionAudioSource.PlayOneShot(selectedSound);
            remainingTime = Mathf.Max(remainingTime, selectedSound.length);// Evite que le client disparaisse avant la fin du son
        }
        else
        {
            Debug.LogWarning("Son de consommation ou AudioSource manquant !");
        }

        yield return new WaitForSeconds(remainingTime);

        RetirerTasseServie();
        if (customer != null)
        {
            customer.CompleteOrder();
        }
    }

    // Libère le slot même si le client est retiré avant la fin de son animation.
    private void RetirerTasseServie()
    {
        if (!boissonServie)
            return;
        if (boissonServie.TryGetComponent(out InteractableObject tasse))
            tasse.ReleaseSlot();
        Destroy(boissonServie);
        boissonServie = null;
    }

    private void OnDestroy()
    {
        RetirerTasseServie();
    }
}
