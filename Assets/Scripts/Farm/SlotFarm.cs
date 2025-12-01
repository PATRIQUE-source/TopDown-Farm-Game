using NUnit.Framework;
using UnityEngine;

public class SlotFarm : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite Hole;
    [SerializeField] private Sprite HoleWithCarrot;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip pickUpSound;
    [SerializeField] private AudioClip readySound;

    [Header("Settings")]
    [SerializeField] private int digAmount;
    [SerializeField] private float waterNecessary;

    [SerializeField] private bool detecting;
    private bool isPlayer;

    private int initialDigAmount;
    private float waterOnHole;
    private bool dugHole;
    private bool hasPickedUp;

    private PlayerInventory playerInventory;

    void Start()
    {
        playerInventory = FindAnyObjectByType<PlayerInventory>();
        initialDigAmount = digAmount;
    }

    void Update()
    {
        if (dugHole)
        {
            if (detecting)
            {
                waterOnHole += 0.1f;
            }

            if (waterOnHole >= waterNecessary && !hasPickedUp)
            {
                audioSource.PlayOneShot(readySound);

                spriteRenderer.sprite = HoleWithCarrot;

                hasPickedUp = true;
            }

            if (Input.GetKeyDown(KeyCode.E) && hasPickedUp && isPlayer)
            {
                audioSource.PlayOneShot(pickUpSound);
                
                spriteRenderer.sprite = Hole;
                playerInventory.carrots++;
                waterOnHole = 0f;

                hasPickedUp = false;
            }
        }
    }

    public void OnHit()
    {
        digAmount--;

        if (digAmount <= initialDigAmount / 2)
        {
            spriteRenderer.sprite = Hole;
            dugHole = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Shovel"))
        {
            //Debug.Log("tome");
            OnHit();
        }

        if (collision.CompareTag("Water"))
        {
            detecting = true;
        }

        if (collision.CompareTag("Player"))
        {
            isPlayer = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Water"))
        {
            detecting = false;
        }
        
        if (collision.CompareTag("Player"))
        {
            isPlayer = false;
        }
    }    
}
