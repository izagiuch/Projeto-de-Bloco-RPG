using UnityEngine;

public class PlayerItems : MonoBehaviour
{

    public int totalWood;
    public int carrots;
    public int fishes;
    public float currentWater;


    public float waterLimit = 50;
    public float carrotsLimit = 10;
    public float woodLimit = 20;
    public float fishesLimit = 5;

    public void WaterLimit(float water)
    {
        if (currentWater <= waterLimit)
        {
            currentWater += water;
        }

    }

}
