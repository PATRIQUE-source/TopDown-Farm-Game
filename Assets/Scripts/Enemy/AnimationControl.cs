using UnityEngine;

public class AnimationControl : MonoBehaviour
{
    private Animator animator;

    private CharAnim charAnim;

    private Skeleton skeleton;

    [Header("Attack configs")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackRange;
    [SerializeField] private LayerMask CharacterLayer;


    private void Start()
    {
        animator = GetComponent<Animator>();
        skeleton = GetComponentInParent<Skeleton>();
    }

    public void PlayAnimation(int value)
    {
        animator.SetInteger("Transition", value);
        charAnim = FindAnyObjectByType<CharAnim>();
    }

    public void Attack()
    {
        if (!skeleton.isDead)
        {
            Collider2D hit = Physics2D.OverlapCircle(attackPoint.position, attackRange, CharacterLayer);

            if (hit != null)
            {
                charAnim.OnHit();
            }
        }
    }

    public void OnHurt ()
    {
        if (skeleton.currentHealth <= 0)
        {
            skeleton.isDead = true;

            animator.SetTrigger("Death");

            Destroy(skeleton.gameObject, 2f);
        }
        else
        {
            animator.SetTrigger("Hit");

            skeleton.currentHealth--;

            skeleton.healthBar.fillAmount = skeleton.currentHealth / skeleton.totalHealth;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
