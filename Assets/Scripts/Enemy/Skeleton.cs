using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class Skeleton : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private AnimationControl animationControl;
    public LayerMask targetLayer;

    [Header("Stats")]
    public float totalHealth;
    public float currentHealth;
    public float attackRadius;

    public Image healthBar;

    private Character target;

    public bool isDead;
    private bool detectPlayer;

    void Start()
    {
        currentHealth = totalHealth;
        target = FindObjectOfType<Character>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
    }

    void Update()
    {
        if (!isDead && detectPlayer)
        {
            agent.isStopped = false;
            agent.SetDestination(target.transform.position);

            if (Vector2.Distance(transform.position, target.transform.position) <= agent.stoppingDistance)
            {
                // stop, attack
                animationControl.PlayAnimation(2);
            }
            else
            {
                // Move
                animationControl.PlayAnimation(1);
            }

            float positionX = target.transform.position.x - transform.position.x;

            if (positionX > 0)
            {
                transform.eulerAngles = new Vector2(0, 0);
            }
            else
            {
                transform.eulerAngles = new Vector2(0, 180);
            }
        }
    }

    private void FixedUpdate()
    {
        DetectPlayer();
    }

    public void DetectPlayer()
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, attackRadius, targetLayer);

        if (hit != null)
        {
            detectPlayer = true;
        } else
        {
            detectPlayer = false;
            animationControl.PlayAnimation(0);
            agent.isStopped = true;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }
}
