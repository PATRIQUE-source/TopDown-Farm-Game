using UnityEngine;

public class FIsh : MonoBehaviour
{
    void Start()
    {

    }

    void Update()
    {

    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerInventory>().fishes++;
            Destroy(gameObject);
        }
    }
}
