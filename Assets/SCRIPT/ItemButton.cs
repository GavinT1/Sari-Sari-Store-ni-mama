using UnityEngine;

public class ItemButton : MonoBehaviour
{
    public ItemData item;

    public void OnClick()
    {
        if (item == null)
        {
            Debug.LogError("❌ ItemData is not assigned.");
            return;
        }

        if (CartManager.Instance == null)
        {
            Debug.LogError("❌ CartManager is not in the scene.");
            return;
        }

        Debug.Log($"✅ Added to cart: {item.itemName} - ₱{item.price}");
        CartManager.Instance.AddToCart(item);
    }
}
