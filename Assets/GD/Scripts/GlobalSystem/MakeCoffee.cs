using System.Collections;
using UnityEngine;

public class MakeCoffee : MonoBehaviour
{
    public bool isInPlaced = false;
    public bool cupIsPlaced = false;
    public bool isTamped = false;
    public bool cupIsEmpty = true;
    public bool isEmpty = true;

    [SerializeField] private FilterClickSFX filterRef;
    [SerializeField] private CoffeeMachineSFX CoffeeMachineSounds;
    [SerializeField] private CoffeeIsInPreparation coffeeIsInPreparation;
    [SerializeField] private TampSFX tampSFX;

    //[SerializeField] private CrankScript crankScript;
    [SerializeField] private Slot slot;

    [Header("Coffee Pouring")]
    [SerializeField] private Transform spoutPoint;
    [SerializeField] private GameObject coffeeStreamPrefab;
    [SerializeField] private float pouringDuration = 6f;

    private GameObject currentCoffeeStream;
    private bool isPouring = false;
    private Coroutine pouringCoroutine;

    [SerializeField] private InteractableObject currentCup;

    public void SetCurrentCup(InteractableObject cup)
    {
        currentCup = cup;
    }

    public void placedEnable()
    {
        isInPlaced = true;
        Debug.Log("is place");
        filterRef.PlaySoundClick();
    }

    public void placedDisable()
    {
        isInPlaced = false;
        Debug.Log("is not place");
    }

    public void startMachine()
    {
        if (isInPlaced == true && isTamped == true)
        {
            if (cupIsPlaced == true && cupIsEmpty == true)
            {
                if (CoffeeMachineSounds != null)
                {
                    CoffeeMachineSounds.PlaySoundMachine();
                }

                coffeeIsInPreparation.DesableRigidbodyOfCupLeverAndFilter();

                cupIsEmpty = false;
                isEmpty = true;
                isTamped = false;

                Debug.Log("is Start");
            }
        }
    }
    public void startGrind(float turnsRecept)
    {
        if (isInPlaced == true && isEmpty == true)
        {
            if (turnsRecept == 1)
            {
                Debug.Log("is Start in 1");
            }
            else if (turnsRecept == 2)
            {
                Debug.Log("is Start in 2");
            }
            else if (turnsRecept == 3)
            {
                Debug.Log("is Start in 3");
                isEmpty = false;
            }
        }
    }
    public void StartCoffeeFromLever()
    {
        Debug.Log("[Coffee] Tentative de démarrage.");

        if (isPouring)
        {
            Debug.Log("[Coffee] Bloqué : déjà en train de verser.");
            return;
        }

        if (!isInPlaced)
        {
            Debug.Log("[Coffee] Bloqué : porte-filtre non installé.");
            return;
        }

        if (!isTamped)
        {
            Debug.Log("[Coffee] Bloqué : café non tassé.");
            return;
        }

        if (!cupIsPlaced || currentCup == null)
        {
            Debug.Log("[Coffee] Bloqué : aucune tasse détectée.");
            return;
        }

        if (spoutPoint == null)
        {
            Debug.Log("[Coffee] Bloqué : SpoutPoint manquant.");
            return;
        }

        if (coffeeStreamPrefab == null)
        {
            Debug.Log("[Coffee] Bloqué : CoffeeStreamPrefab manquant.");
            return;
        }

        CupState cupState = currentCup.GetComponentInChildren<CupState>();

        if (cupState == null)
        {
            Debug.Log("[Coffee] Bloqué : CupState absent de la tasse.");
            return;
        }

        if (!cupState.cupIsEmpty)
        {
            Debug.Log("[Coffee] Bloqué : la tasse n'est pas vide.");
            return;
        }

        Debug.Log("[Coffee] Toutes les conditions sont validées !");

        isPouring = true;
        isTamped = false;
        isEmpty = true;

        if (CoffeeMachineSounds != null)
        {
            CoffeeMachineSounds.PlaySoundMachine();
        }

        currentCoffeeStream = Instantiate(
            coffeeStreamPrefab,
            spoutPoint.position,
            spoutPoint.rotation,
            spoutPoint
        );

        CoffeeStreamEffect streamEffect =
            currentCoffeeStream.GetComponent<CoffeeStreamEffect>();

        if (streamEffect != null)
        {
            streamEffect.PlayStream();
        }

        Debug.Log("[Coffee] Jet instancié.");

        pouringCoroutine = StartCoroutine(FillCupOverTime(cupState));
    }
    private IEnumerator FillCupOverTime(CupState cupState)
    {
        float elapsedTime = 0f;

        while (elapsedTime < pouringDuration)
        {
            elapsedTime += Time.deltaTime;
            float fillAmount = Mathf.Clamp01(elapsedTime / pouringDuration);
            cupState.SetFillAmount(fillAmount);
            yield return null;
        }

        cupState.SetFillAmount(1f); // Finalise le remplissage

        cupState.cupIsEmpty = false;

        cupIsEmpty = false;

        if (currentCup != null)
        {
            currentCup.isFinalDrink = true;
            currentCup.itemID = "coffee";
        }
        Debug.Log("[Coffee] Tasse remplie et final drink.");
        StopCoffeeFromLever();
    }
    public void StopCoffeeFromLever()
    {
        isPouring = false;

        if (pouringCoroutine != null)
        {
            pouringCoroutine = null;
        }

        if (currentCoffeeStream != null)
        {
            Destroy(currentCoffeeStream);
            currentCoffeeStream = null;
        }

        Debug.Log("[Coffee] Cycle terminé. Jet supprimé.");
    }
    public void Stamped()
    {
        if (isEmpty == false && isTamped == false)
        {
            tampSFX.PlaySoundTamp();
            isTamped = true;
            Debug.Log("is Stamped");
        }
    }
}