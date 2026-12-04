using UnityEngine;

// Battle-only animation for the enemy model: idle, attack, damage. One per battle scene.
public class EnemyAnimator : MonoBehaviour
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
