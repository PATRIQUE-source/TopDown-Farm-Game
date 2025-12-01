using System;
using UnityEngine;

public class Water : MonoBehaviour
{
    [SerializeField] private bool playerDetected;

    [SerializeField] private int waterAmount;

    private PlayerInventory playerInventory;

    void Start()
    {
        playerInventory = FindAnyObjectByType<PlayerInventory>();
    }

    void Update()
    {
        if (playerDetected == true && Input.GetKeyDown(KeyCode.E))
        {
            playerInventory.AddWater(waterAmount);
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
