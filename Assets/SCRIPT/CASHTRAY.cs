using UnityEngine;

public class CASHTRAY : MonoBehaviour
{
    public GameObject calculatorUI;
    public Cashier cashierScript;

    public void OpenCalculator()
    {
        calculatorUI.SetActive(true);
        if (cashierScript != null)
        {
            cashierScript.RefreshUI(); 
        }
        else
        {
            Debug.LogError("❌ Cashier script not assigned in CASHTRAY!");
        }
    }
}
