using UnityEngine;

public class Fishing : MonoBehaviour
{
    [SerializeField] private bool playerDetected;

    private PlayerInventory playerInventory;
    private CharAnim charAnim;

    void Start()
    {
        playerInventory = FindAnyObjectByType<PlayerInventory>();
        charAnim = playerInventory.GetComponent<CharAnim>();
    }

    void Update()
    {
        if (playerDetected == true && Input.GetKeyDown(KeyCode.E))
        {
            charAnim.OnFishingStarted();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerDetected = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerDetected = false;
        }
    }
}
