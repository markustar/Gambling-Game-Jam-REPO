using UnityEngine;
using System.Collections.Generic;

public class AuctionManager : MonoBehaviour
{
    public int currentLevel;
    public int whatPlayerPicked;
    public int whatEnemyPicked;


    [SerializeField] private float statsMultiplayer;

    private List<GameObject> playersObjects = new List<GameObject>();
    private List<GameObject> enemiesObjects = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        statsMultiplayer = 0.4f + 0.2f * currentLevel;
    }

    public void NextLevel()
    {
        currentLevel += 1;
    }

    public void SetPlayerChoice(int x)
    {
        whatPlayerPicked = x;
    }



}
