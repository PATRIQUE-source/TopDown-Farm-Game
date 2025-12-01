using System.Collections.Generic;
using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;
using UnityEngine.UI;
using Image = UnityEngine.UI.Image;

public class HUDController : MonoBehaviour
{
    [Header("Items")]
    [SerializeField] private Image waterUIBar;
    [SerializeField] private Image woodUIBar;
    [SerializeField] private Image carrotUIBar;
    [SerializeField] private Image fishUIBar;

    [Header("Tools")]
    // [SerializeField] private Image axeUIIcon;
    // [SerializeField] private Image ShovelUIIcon;
    // [SerializeField] private Image BucketUIIcon;

    public List<Image> toolsUI = new List<Image>();
    [SerializeField] private Color selectedColor;
    [SerializeField] private Color defaultcolor;

    private PlayerInventory playerInventory;
    private Character character;

    private void Awake()
    {
        playerInventory = FindAnyObjectByType<PlayerInventory>();
        character = playerInventory.GetComponent<Character>();
    }

    void Start()
    {
        waterUIBar.fillAmount = 0f;
        woodUIBar.fillAmount = 0f;
        carrotUIBar.fillAmount = 0f;
        fishUIBar.fillAmount = 0f;
    }

    void Update()
    {
        waterUIBar.fillAmount = playerInventory.currentWater / playerInventory.waterLimit;
        woodUIBar.fillAmount = playerInventory.totalWood / playerInventory.woodLimit;
        carrotUIBar.fillAmount = playerInventory.carrots / playerInventory.carrotLimit;
        fishUIBar.fillAmount = playerInventory.fishes / playerInventory.fishlimit;

        //toolsUI[character.handlingObject].color = Selectedcolor;
    }

    public void IconAlpha(int select)
    {
        for (int i = 1; i < toolsUI.Count; i++)
        {
            if (i == character.handlingObject)
            {
                toolsUI[i].color = selectedColor;
            }
            else
            {
                toolsUI[i].color = defaultcolor;
            }
        }
    }
}
