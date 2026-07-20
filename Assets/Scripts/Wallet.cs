using TMPro;
using UnityEngine;

public class Wallet : MonoBehaviour
{
    public TMP_Text coinText;
    public int totalCoins;

    void Start()
    {
        UpdateUI();
    }

    public void AddCoins(int amount)
    {
        totalCoins += amount;
        UpdateUI();
    }

    public bool SpendCoins(int amount)
    {
        if (totalCoins < amount)
            return false;

        totalCoins -= amount;
        UpdateUI();
        return true;
    }

    void UpdateUI()
    {
        if (coinText != null)
            coinText.text = "Монеты: " + totalCoins;
    }
}
