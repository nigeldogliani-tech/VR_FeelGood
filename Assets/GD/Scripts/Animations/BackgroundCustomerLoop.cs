using UnityEngine;

public class BackgroundCustomerLoop : MonoBehaviour
{
    public enum BackgroundAnimation
    {
        Idle,
        Drink
    }

    [Header("Character")]
    [SerializeField] private Animator animator;

    [Header("Animation Choice")]
    [SerializeField]
    private BackgroundAnimation animationToPlay =
        BackgroundAnimation.Idle;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (animator == null)
        {
            Debug.LogError( "Animator manquant sur le client décoratif : " + name);

            enabled = false;
            return;
        }
        animator.applyRootMotion = false;
    }

    private void Start()
    {
        PlaySelectedAnimation();
    }

    private void PlaySelectedAnimation()
    {
        string stateName = animationToPlay.ToString();

        animator.Play(
            "Base Layer." + stateName,
            0,
            0f
        );
    }
}
