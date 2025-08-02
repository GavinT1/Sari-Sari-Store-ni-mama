using UnityEngine;
using TMPro;

public class Cashier : MonoBehaviour
{
    public TextMeshProUGUI totalText;
    public TextMeshProUGUI inputText;
    public TextMeshProUGUI givenText;
    public GameObject calculatorUI;

    public CartManager orderManager;
    public CustomerManager customerManager;

    private string inputAmount = "";

    void Start()
    {
        RefreshUI();
    }

    public void OnNumberClick(string number)
    {
        Debug.Log("👉 Clicked number: " + number);
        inputAmount += number;
        inputText.text = "INPUT: ₱" + inputAmount;
    }

    public void OnDeleteClick()
    {
        if (inputAmount.Length > 0)
        {
            inputAmount = inputAmount.Substring(0, inputAmount.Length - 1);
            inputText.text = "INPUT: ₱" + inputAmount;
        }
    }

    public void OnEnterClick()
{
    if (int.TryParse(inputAmount, out int playerChange))
    {
        int total = orderManager.GetTotalCost();
        int customerGiven = customerManager.customerGivenAmount;

        int correctChange = customerGiven - total;

        totalText.text = "TOTAL: ₱" + total;
        givenText.text = "GIVEN: ₱" + customerGiven;

        if (playerChange == correctChange)
{
    var cartItems = orderManager.GetCartItems();

    if (customerManager.IsOrderCorrect(cartItems))
    {
        customerManager.DeliverCorrect();
    }
    else
    {
        customerManager.Penalty(); 
        Debug.LogWarning("❌ Wrong item delivered!");
    }

    orderManager.ResetOrder();
    inputAmount = "";
    RefreshUI();

    if (calculatorUI != null)
        calculatorUI.SetActive(false);
}
else
{
    customerManager.Penalty(); // ❌ wrong sukli
    Debug.LogWarning("❌ Mali ang sukli!");
    inputAmount = "";
    RefreshUI();
}
    }
    else
    {
        
        Debug.LogWarning("❌ Invalid input!");
        customerManager.Penalty();
        inputAmount = "";
        RefreshUI();
    }
}




    public void RefreshUI()
    {
        if (orderManager == null || customerManager == null)
        {
            Debug.LogError("⚠ Missing references on Cashier script!");
            return;
        }

        totalText.text = "TOTAL: ₱" + orderManager.GetTotalCost();
        inputText.text = "INPUT: ₱";
        givenText.text = "GIVEN: ₱" + customerManager.customerGivenAmount;
    }
}
