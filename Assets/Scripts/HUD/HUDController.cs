using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    [SerializeField] private Image waterUIBar;
    [SerializeField] private Image woodUIBar;
    [SerializeField] private Image carrotUIBar;
    [SerializeField] private Image fishUIBar;

    //[SerializeField] private Image axeUIBar;
    //[SerializeField] private Image shoveUIBar;
    //[SerializeField] private Image bucketUIBar;

    public List<Image> toolsUI = new List<Image>();

    [SerializeField] private Color selectColor;
    [SerializeField] private Color alphaColor;

    private PlayerItems playerItems;
    private Player player;

    private void Awake()
    {
        playerItems = FindFirstObjectByType<PlayerItems>();
        player = playerItems.GetComponent<Player>();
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
        waterUIBar.fillAmount = playerItems.currentWater / playerItems.waterLimit;
        woodUIBar.fillAmount = playerItems.totalWood / playerItems.woodLimit;
        carrotUIBar.fillAmount = playerItems.carrots / playerItems.carrotsLimit;
        fishUIBar.fillAmount = playerItems.fishes / playerItems.fishesLimit;

        //toolsUI[player.handlingObj].color = selectColor;

        for (int i = 0; i < toolsUI.Count; i++)
        {
            // Verifica se o elemento da lista não está vazio antes de mexer na cor
            if (toolsUI[i] != null)
            {
                if (i == player.handlingObj)
                {
                    toolsUI[i].color = selectColor;
                }
                else
                {
                    toolsUI[i].color = alphaColor;
                }
            }
        }


    }
}
