using UnityEngine;

public class CustomerVisualController : MonoBehaviour
{
    [Header("Character Animator")]
    [SerializeField] private Animator animator;

    [Header("Animator Settings")]
    [SerializeField] private string idleStateName = "Idle";
    [SerializeField] private string drinkTriggerName = "PlayDrink";

    private int drinkTriggerHash;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (animator == null)
        {
            Debug.LogError("Animator manquant sur le client !");
            return;
        }

        drinkTriggerHash = Animator.StringToHash(drinkTriggerName);
    }

    private void Start()
    {
        PlayIdle();
    }

    public void PlayIdle()
    {
        if (animator == null)
            return;

        animator.Play(idleStateName, 0, 0f);
    }

    public void MoveToTable(Transform tableSpawnPoint)
    {
        if (tableSpawnPoint == null)
            return;

        transform.SetPositionAndRotation(
            tableSpawnPoint.position,
            tableSpawnPoint.rotation
        );

        PlayDrinkOnce();
    }

    public void PlayDrinkOnce()
    {
        if (animator == null)
            return;

        animator.ResetTrigger(drinkTriggerHash);
        animator.SetTrigger(drinkTriggerHash);
    }
}
