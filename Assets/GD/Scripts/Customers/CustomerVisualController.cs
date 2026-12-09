using UnityEngine;

public class CustomerVisualController : MonoBehaviour
{
    [Header("Character Animator")]
    [SerializeField] private Animator animator;

    [Header("Animator Settings")]
    [SerializeField] private string idleStateName = "Idle";
    [SerializeField] private string drinkStateName = "Drink";
    // Bool du CustomerAnimatorController : Idle <-> Drink.
    [SerializeField] private string drinkingBoolName = "IsDrinking";

    private int drinkingBoolHash;
    private bool isDrinking;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (animator == null)
            animator = GetComponentInParent<Customer>()?.GetComponentInChildren<Animator>();

        if (animator == null)
        {
            Debug.LogError("Animator manquant sur le client !");
            return;
        }

        drinkingBoolHash = Animator.StringToHash(drinkingBoolName);
    }

    private void Start()
    {
        PlayIdle();
    }

    private void Update()
    {
        // Le clip Drink ne boucle pas : on le relance tant que le client consomme.
        if (!isDrinking || animator == null)
            return;

        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);

        if (!animator.IsInTransition(0) &&
            state.IsName(drinkStateName) &&
            state.normalizedTime >= 1f)
        {
            animator.Play(drinkStateName, 0, 0f);
        }
    }

    public void PlayIdle()
    {
        isDrinking = false;

        if (animator == null)
            return;

        animator.SetBool(drinkingBoolHash, false);
        animator.Play(idleStateName, 0, 0f);
    }

    public void MoveToTable(Transform tableSpawnPoint)
    {
        if (tableSpawnPoint == null)
            return;

        // Déplace tout le client (racine), pas seulement cet objet enfant.
        Customer customer = GetComponentInParent<Customer>();
        Transform root = customer != null ? customer.transform : transform;

        root.SetPositionAndRotation(
            tableSpawnPoint.position,
            tableSpawnPoint.rotation
        );

        StartDrinking();
    }

    public void StartDrinking()
    {
        isDrinking = true;

        if (animator != null)
            animator.SetBool(drinkingBoolHash, true);
    }

    public void StopDrinking()
    {
        isDrinking = false;

        if (animator != null)
            animator.SetBool(drinkingBoolHash, false);
    }
}
