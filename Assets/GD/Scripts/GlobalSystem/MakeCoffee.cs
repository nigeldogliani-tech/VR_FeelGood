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
    [SerializeField] private float pouringDuration = 4f;

    private GameObject currentCoffeeStream;
    private bool isPouring = false;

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

                CreateCoffee();

                Debug.Log("is Start");
            }
        }
    }

    // START COFFEE WHEN LEVER IS PULLED
    public void StartCoffeeFromLever()
    {
        if (isPouring)
            return;

        if (!cupIsPlaced || currentCup == null)
            return;

        if (spoutPoint == null || coffeeStreamPrefab == null)
            return;

        CupState cupState = currentCup.GetComponent<CupState>();

        if (cupState == null || !cupState.cupIsEmpty)
            return;

        isPouring = true;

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

        // Start filling the cup
        CreateCoffee();
    }

    // STOP COFFEE WHEN LEVER IS RELEASED
    public void StopCoffeeFromLever()
    {
        if (!isPouring)
            return;

        if (currentCoffeeStream != null)
        {
            Destroy(currentCoffeeStream);
        }

        currentCoffeeStream = null;
        isPouring = false;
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

    public void Stamped()
    {
        if (isEmpty == false && isTamped == false)
        {
            tampSFX.PlaySoundTamp();
            isTamped = true;
            Debug.Log("is Stamped");
        }
    }

    public void CreateCoffee()
    {
        if (currentCup == null)
        {
            Debug.LogWarning("Aucune tasse trouvée !");
            return;
        }

        CupState cupState = currentCup.GetComponent<CupState>();

        if (cupState != null)
        {
            cupState.cupIsEmpty = false;
        }

        currentCup.isFinalDrink = true;
        currentCup.itemID = "coffee";

        Debug.Log("La tasse contient maintenant un café !");
    }
}