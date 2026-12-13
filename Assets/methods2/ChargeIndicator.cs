using UnityEngine;

public class ChargeIndicator : MonoBehaviour
{
    public MeshRenderer indicator;

    void Start()
    {
        int percent = 75;

        Color chargeColor = GetChargeColor(percent);
        indicator.material.color = chargeColor;

        Debug.Log("Заряд контроллера: " + percent + "%");
    }

    Color GetChargeColor(int percent)
    {
        if (percent < 50)
            return Color.red;
        else if (percent < 100)
            return Color.yellow;
        else
            return Color.green;
    }
}