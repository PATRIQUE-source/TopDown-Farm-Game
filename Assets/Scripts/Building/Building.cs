using UnityEngine;

public class Building : MonoBehaviour
{
    [Header("Building values")]
    [SerializeField] private Color startColor;
    [SerializeField] private Color endColor;
    [SerializeField] private float timeToBuild;
    [SerializeField] private int woodNecessary;

    [Header("Components")]
    [SerializeField] private SpriteRenderer buildingSprite;
    [SerializeField] private SpriteRenderer roofSprite = null;
    [SerializeField] private Transform location;
    [SerializeField] private Transform location1;
    [SerializeField] private GameObject collider;
    

    private float timeCount;
    private bool beginConstruction;

    private bool playerDetected;

    private Character character;
    private CharAnim charAnim;
    private PlayerInventory playerInventory;

    void Start()
    {
        character = FindAnyObjectByType<Character>();
        charAnim = character.GetComponent<CharAnim>();
        playerInventory = character.GetComponent<PlayerInventory>();
    }

    void Update()
    {
        if (playerDetected == true && Input.GetKeyDown(KeyCode.E) && playerInventory.totalWood >= woodNecessary)
        {
            beginConstruction = true;
            charAnim.OnHammeringStarted();

            buildingSprite.color = startColor;
            roofSprite.color = startColor;

            if (character.transform.rotation.y >= 0)
            {
                charAnim.transform.position = location.position;
            }
            else
            {
                charAnim.transform.position = location1.position;
            }

            character.cantMove = true;

            playerInventory.totalWood -= woodNecessary;
        }

        if (beginConstruction == true)
        {
            timeCount += Time.deltaTime;

            if (timeCount >= timeToBuild)
            {
                //casa finalizada
                charAnim.OnHammeringEnded();

                beginConstruction = false;

                buildingSprite.color = endColor;
                roofSprite.color = endColor;

                character.cantMove = false;

                collider.SetActive(true);
            }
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
