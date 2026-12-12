using TMPro;
using UnityEngine;

public class CoinUI : MonoBehaviour
{
    public TextMeshProUGUI coinText;
    public static int coinCount { get => GameSession.Coins; set => GameSession.SetCoins(value); }
    void OnEnable() { GameSession.CoinsChanged += Refresh; Refresh(GameSession.Coins); }
    void OnDisable() => GameSession.CoinsChanged -= Refresh;
    void Refresh(int count) { if (coinText != null) coinText.text = count.ToString(); }
}
