using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;

public class NPCPath : MonoBehaviour
{
    public float speed;
    public float initialSpeed;
    private int index;
    private Animator animator;
    public List<Transform> paths = new List<Transform>();

    void Start ()
    {
        initialSpeed = speed;
        animator = GetComponent<Animator>();
    }
 
    void Update()
    {
        if(DialogueControl.instance.isShowing)
        {
            speed = 0f;
            animator.SetBool("IsWalking", false);
        }
        else
        {
            speed  = initialSpeed;
            animator.SetBool("IsWalking", true);
        }

        transform.position = Vector2.MoveTowards(transform.position, paths[index].position, speed * Time.deltaTime);

        if(Vector2.Distance(transform.position, paths[index].position) < 0.1f)
        {
            if(index < paths.Count - 1)
            {
                index ++;
            }
            else
            {
                index  = 0;
            }
        }

        Vector2 direction = paths[index].position - transform.position;

        if(direction.x > 0)
        {
            transform.eulerAngles = new Vector2(0,0);
        }

        if (direction.x < 0)
        {
            transform.eulerAngles = new Vector2(0,180);
        }
    }
}
