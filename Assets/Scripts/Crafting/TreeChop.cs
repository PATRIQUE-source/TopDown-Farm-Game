using System.Threading;
using Unity.VisualScripting;
using UnityEngine;

public class TreeChop : MonoBehaviour
{
    [SerializeField] private float treeHealth;
    [SerializeField] private Animator treeAnimator;
    [SerializeField] private GameObject woodPrefab;
    [SerializeField] private int totalWood;
    [SerializeField] private ParticleSystem leaves;

    private bool isCut;

    void Start()
    {
        
    }


    void Update()
    {
        
    }

    public void OnHit ()
    {
        treeHealth --;

        treeAnimator.SetTrigger("isHit");
        leaves.Play();

        if (treeHealth <= 0)
        {
            for (int i = 0; i < totalWood; i++)
            {
                //randomizar a direção de cada log dropado
                Instantiate(woodPrefab, transform.position, transform.rotation);
            }

            treeAnimator.SetTrigger("Cut");

            isCut = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Axe") && !isCut)
        {
            OnHit();
        }
    }
}
