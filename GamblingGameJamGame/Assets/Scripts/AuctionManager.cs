using UnityEngine;

public class AuctionManager : MonoBehaviour
{
    public GameObject auctionObject;
    public int currentLevel;

    [SerializeField] private float statsMultiplayer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        statsMultiplayer = 0.4f + 0.2f * currentLevel;
    }

    

}
