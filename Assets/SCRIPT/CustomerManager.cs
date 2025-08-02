using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CustomerManager : MonoBehaviour

{
    [Header("Voice Over")]

    public AudioClip pabiliBoy;
    public AudioClip pabiliGirl;
    private AudioSource voiceSource;
    [Header("Customer Visuals")]
    public List<GameObject> customerImages;
    public GameObject SpeechBubble;

    [Header("UI Text")]
    public TextMeshProUGUI orderText;
    public TextMeshProUGUI timerText;

    [Header("Order Data")]
    public List<ItemData> availableItems;

    private List<ItemData> currentOrder = new List<ItemData>();
    
    private float customerTimer = 15f;
    private float currentCustomerTime = 0f;
    [Header("Timer")]
    public float gameTime = 60f;
    private float remainingTime;
    private bool gameRunning = true;

    private GameObject currentCustomer;

    public int customerGivenAmount { get; private set; }
    public Cashier cashier;
    public CartManager cartManager;
    public int currentProfit = 0;
    public int targetProfit = 250;
    public TextMeshProUGUI profitText;
    public GameObject gameOverPanel;
    public GameObject endGamePanel; 

    void Start()
    {
        voiceSource = gameObject.AddComponent<AudioSource>();
        remainingTime = gameTime;
        currentCustomerTime = customerTimer;

        GenerateOrder();
        ShowCustomer();
    }

    void Update()
    {
        if (!gameRunning) return;

        remainingTime -= Time.deltaTime;
        currentCustomerTime -= Time.deltaTime;

        timerText.text = $"Time: {Mathf.Ceil(remainingTime)}s";

        if (remainingTime <= 0f)
        {
            gameRunning = false;
            EndGame();
            return;
        }

        if (currentCustomerTime <= 0f)
        {
            Debug.Log("⏱ Auto-changed customer");
            NextCustomer();
            currentCustomerTime = customerTimer;
        }
    }

    void UpdateProfitUI()
    {
        profitText.text = "PROFIT: ₱" + currentProfit;
    }

    void GenerateOrder()
    {
        if (availableItems == null || availableItems.Count == 0)
        {
            Debug.LogError("❌ No items in 'availableItems' list! Please assign them in the Inspector.");
            return;
        }

        currentOrder.Clear();
        int count = Random.Range(1, 3);

        for (int i = 0; i < count; i++)
        {
            ItemData randomItem = availableItems[Random.Range(0, availableItems.Count)];
            if (!currentOrder.Contains(randomItem))
                currentOrder.Add(randomItem);
        }

        string orderSentence = "Pabili po ng " + string.Join(" at ", currentOrder.ConvertAll(i => i.itemName));
        orderText.text = orderSentence;

        int total = GetTotalCost();
        SetGivenAmount(total);
        cashier.RefreshUI();
    }

    void SetGivenAmount(int total)
    {
        int[] possibleAmounts = { 30, 40, 50, 100, 150, 300 };
        foreach (int amt in possibleAmounts)
        {
            if (amt >= total)
            {
                customerGivenAmount = amt;
                Debug.Log("💰 Customer gave: ₱" + customerGivenAmount);
                return;
            }
        }

        customerGivenAmount = total;
        Debug.LogWarning("⚠ Defaulting customer given amount to exact total: ₱" + total);

    }

    void ShowCustomer()
    {

        foreach (GameObject customer in customerImages)
        {
            customer.SetActive(false);
        }


        int index = Random.Range(0, customerImages.Count);
        currentCustomer = customerImages[index];
        currentCustomer.SetActive(true);


        SpeechBubble.SetActive(true);

        string name = currentCustomer.name.ToLower();
        if (name.Contains("girl"))
        {
            PlayVoice(pabiliGirl);
        }
        else if (name.Contains("boy"))
        {
            PlayVoice(pabiliBoy);
        }

        Debug.Log("🧍 Showing customer: " + currentCustomer.name);
    }

    void PlayVoice(AudioClip clip)
    {
        if (voiceSource == null || clip == null) return;

        voiceSource.clip = clip;
        voiceSource.Play();
    }


    void NextCustomer()
    {
        GenerateOrder();
        ShowCustomer();

        if (cashier != null) cashier.RefreshUI();
        if (cartManager != null) cartManager.ResetCart();
    }

    void EndGame()
    {
        Debug.Log("🛑 EndGame triggered!");
        if (currentCustomer != null)
            currentCustomer.SetActive(false);
        SpeechBubble.SetActive(false);
        orderText.text = "Time's up!";

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

    }


    public void DeliverCorrect()
    {
        int total = GetTotalCost();
        currentProfit += total;
        UpdateProfitUI();

        if (currentProfit >= targetProfit)
        {
            GameOver(true);
            return;
        }
        Debug.Log("✅ Correct order delivered.");
        NextCustomer();
        currentCustomerTime = customerTimer;
    }

    public void Penalty()
    {
        currentProfit -= 5;
        if (currentProfit < 0) currentProfit = 0;
        UpdateProfitUI();
    }

    public List<ItemData> GetCurrentOrder()
    {
        return currentOrder;
    }

    public int GetTotalCost()
    {
        int total = 0;
        foreach (var item in currentOrder)
        {
            total += item.price;
        }
        return total;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public bool IsOrderCorrect(List<CartManager.CartItem> cartItems)
    {
    if (cartItems.Count != currentOrder.Count) return false;

    foreach (var orderItem in currentOrder)
    {
        bool matchFound = false;
        foreach (var cartItem in cartItems)
        {
            if (cartItem.item == orderItem && cartItem.quantity == 1)
            {
                matchFound = true;
                break;
            }
        }

        if (!matchFound)
            return false; 
    }

    return true; 
    }


    void GameOver(bool win)
    {
        gameRunning = false;

        if (currentCustomer != null)
            currentCustomer.SetActive(false);

        SpeechBubble.SetActive(false);

        if (endGamePanel != null)
            endGamePanel.SetActive(true);

        Debug.Log(win ? "🏁 You won!" : "🕒 Game over!");

        gameRunning = false;
    }
}
