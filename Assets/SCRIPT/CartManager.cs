using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class CartManager : MonoBehaviour
{
    public Cashier cashier; 

    public static CartManager Instance;

    [System.Serializable]
    public class CartItem
    {
        public ItemData item;
        public int quantity;

        public CartItem(ItemData item)
        {
            this.item = item;
            this.quantity = 1;
        }
    }

    public TextMeshProUGUI orderListText;
    public TextMeshProUGUI totalText;

    private List<CartItem> cart = new List<CartItem>();
    private int total = 0;

    void Awake()
    {
        Instance = this;
        UpdateUI();
    }

    public List<CartItem> GetCartItems()
    {
    return new List<CartItem>(cart);
    }

    public void AddToCart(ItemData newItem)
    {
        CartItem existing = cart.Find(ci => ci.item == newItem);

        if (existing != null)
        {
            existing.quantity++;
        }
        else
        {
            cart.Add(new CartItem(newItem));
        }

        total += newItem.price;
        UpdateUI();
    }

    void UpdateUI()
    {
        orderListText.text = " \n";
        foreach (CartItem ci in cart)
        {
            orderListText.text += $"{ci.item.itemName} x{ci.quantity}\n";
        }

        totalText.text = $"Total: ₱{total}";
        if (cashier != null)
        {
            cashier.RefreshUI();
        }
    }

    public void ResetCart()
    {
        cart.Clear();
        total = 0;
        UpdateUI();
    }

    public int GetTotalCost()
    {
        return total;
    }

    public void ResetOrder()
    {
        ResetCart();
    }
}
