using UnityEngine;

public class LODCostCalculator : MonoBehaviour
{
    public int[] lodCosts;

    void Start()
    {
        int sum1 = SumCost(100, 50, 20);
        Debug.Log("Сумма (явно): " + sum1);

        int sum2 = SumCost(lodCosts);
        Debug.Log("Сумма (из массива): " + sum2);
    }

    int SumCost(params int[] costs)
    {
        int total = 0;

        foreach (int cost in costs)
        {
            total += cost;
        }

        return total;
    }
}