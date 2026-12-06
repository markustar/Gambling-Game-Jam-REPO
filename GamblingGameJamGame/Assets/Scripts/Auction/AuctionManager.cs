using UnityEngine;
using System.Collections.Generic;

public class AuctionManager : MonoBehaviour
{
    public GameObject auctionObject;
    public int currentLevel;
    public int objectPickUpChance;

    public List<int> basePickUpChance;
    [SerializeField] private float statsMultiplayer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        basePickUpChance = new List<int> {3,5,8,12,17,23,30,40,52,68,100};
        statsMultiplayer = 0.4f + 0.2f * currentLevel;
    }

    public void NextLevel()
    {
        currentLevel += 1;
    }

}
