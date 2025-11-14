using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerInventory : MonoBehaviour
{
    public static PlayerInventory Instance;

    [Header("UI")]
    public Slider BarValue;
    public TextMeshProUGUI CoinText;

    [Header("Win Settings")]
    public int coinsToWin = 100;
    private int coin = 0;

    private void Awake()
    {
        Instance = this;
        BarValue.maxValue = coinsToWin;
        UpdateUI();
    }

    public void AddCoin(int amount, CoinType type)
    {
        switch (type)
        {
            case CoinType.Red: coin += amount * 1; break;
            case CoinType.Green: coin += amount * 2; break;
            case CoinType.Blue: coin += amount * 3; break;
        }

        UpdateUI();
        CheckWinCondition();
        AudioManager.Instance.Play("PickCoin");
    }

    private void UpdateUI()
    {
        BarValue.value = coin;
        CoinText.text = $"{coin.ToString("D2")}/{coinsToWin.ToString("D2")}";
    }

    private void CheckWinCondition()
    {
        if (coin >= coinsToWin)
        {
            GameManager.Instance.GameOver(true);
        }
    }
}
