using TMPro;
using UnityEngine;

public class DiscountCalculation : MonoBehaviour
{
    [Header("Discount Settings")]
    [SerializeField] private float baseDiscount = 5.0f;
    [SerializeField] private float maxVariableDiscount = 15.0f;
    [SerializeField] private float constantK = 4000f; // Controls the curve shape
    [Space]
    [Header("Text Settings")]
    [SerializeField] private TextMeshProUGUI discountText;

    /// <summary>
    /// Calculates the total discount based on the player's score.
    /// Formula: 5 + ((15 * Score^3) / (Score^3 + 4000))
    
    public void GetFinalDiscount(float score)
    {
        // We use float for math to avoid integer division issues
        float s = score;

        // Calculate S^3
        float scoreCubed = Mathf.Pow(s, 3);

        // The Saturation Calculation
        float variablePart = (maxVariableDiscount * scoreCubed) / (scoreCubed + constantK);

        float totalDiscount = baseDiscount + variablePart;

        // Safety Clamp: Ensures it never goes below 5% or above 20% 
        // regardless of score or math anomalies.
        totalDiscount = Mathf.Clamp(totalDiscount, baseDiscount, baseDiscount + maxVariableDiscount);

        totalDiscount = Mathf.RoundToInt(totalDiscount);
        ShowDiscount(totalDiscount);
    }

    private void ShowDiscount(float discountAmount)
    {
        discountText.text = discountAmount.ToString() + "%";
    }
}
