using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CharAnim : MonoBehaviour
{
    private Character character;
    private Animator animator;
    private PlayerInventory playerInventory;

    private bool isRecovering;
    private float recoverTime = 1f;
    private float recoverCounter;

    [Header("Attack Settings")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackRange = 0.5f;
    [SerializeField] private LayerMask enemyLayer;

    void Start()
    {
        character = GetComponent<Character>();
        animator = GetComponent<Animator>();
        playerInventory = GetComponent<PlayerInventory>();
    }

    void Update()
    {
        OnMove();
        OnRun();
        OnAttack();

        if (isRecovering)
        {
            recoverCounter += Time.deltaTime;

            if (recoverCounter >= recoverTime)
            {
                isRecovering = false;
                recoverCounter = 0f;
            }
        }
    }

    #region Movement
    void OnMove()
    {
        if (character.direction.sqrMagnitude > 0)
        {
            if (character.isRolling == true)
            {
                if (!animator.GetCurrentAnimatorStateInfo(0).IsName("Rolling"))
                animator.SetTrigger("IsRolling");
            }
            else
            {
                animator.SetInteger("Transition", 1);
            }
        }
        else
        {
            animator.SetInteger("Transition", 0);
        }

        if (character.direction.x > 0)
        {
            transform.eulerAngles = new Vector2(0, 0);
        }

        if (character.direction.x < 0)
        {
            transform.eulerAngles = new Vector2(0, 180);
        }

        if (character.isCutting)
        {
            animator.SetInteger("Transition", 3);
        }

        if (character.isDigging)
        {
            animator.SetInteger("Transition", 4);
        }

        if (character.isWatering)
        {
            animator.SetInteger("Transition", 5);
        }

        if (character.isAttacking)
        {
            animator.SetInteger("Transition", 6);
        }
    }

    void OnRun()
    {
        if (character.isRunning == true && character.direction.sqrMagnitude > 0)
        {
            animator.SetInteger("Transition", 2);
        }
    }

    #endregion Movement

    #region Actions
    public void OnFishingStarted()
    {
        character.cantMove = true;
        animator.SetTrigger("IsFishing");
    }

    public void OnFishingFinished()
    {
        character.cantMove = false;
        playerInventory.CatchAFish();
    }

    public void OnHammeringStarted()
    {
        animator.SetBool("Hammering", true);
    }

    public void OnHammeringEnded()
    {
        animator.SetBool("Hammering", false);
    }

    #endregion Actions

    #region Combat
    public void OnHit()
    {
        if (!isRecovering)
        {
            animator.SetTrigger("Hit");

            isRecovering = true;
        }
    }

    public void OnAttack()
    {
        if (character.handlingObject == 4)
        {
            if (Input.GetMouseButtonDown(0))
            {
                character.isAttacking = true;
                character.speed = 0f;
            }
            if (Input.GetMouseButtonUp(0))
            {
                character.isAttacking = false;
                character.speed = character.initialSpeed;
            }
        }
    }

    public void SwordContact()
    {
        Collider2D hit = Physics2D.OverlapCircle(attackPoint.position, attackRange, enemyLayer);

        if (hit != null)
        {
            //Debug.Log("Enemy Hit");
            hit.GetComponentInChildren<AnimationControl>().OnHurt();
        }
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }

    #endregion Combat
}
