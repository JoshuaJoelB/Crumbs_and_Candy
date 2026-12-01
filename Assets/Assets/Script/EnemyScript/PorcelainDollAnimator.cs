using UnityEngine;

// Battle-only animation for the Porcelain Doll enemy. Only present in the Porcelain battle scene.
public class PorcelainDollAnimator : MonoBehaviour
{
    [SerializeField] RuntimeAnimatorController controller;

    Animator animator;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        if (animator == null) animator = gameObject.AddComponent<Animator>();
        if (controller != null) animator.runtimeAnimatorController = controller;
    }

    public void Attack()
    {
        if (animator != null) animator.SetTrigger("Attack");
    }

    public void Damage()
    {
        if (animator != null) animator.SetTrigger("Damage");
    }
}
