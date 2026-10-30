using TMPro;
using UnityEngine;

public class MoneyDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI moneyText;
    [SerializeField] private ScalePunch moneyPunch;
    private double lastMoney;

    void Start()
    {
        GameManager.Instance.OnMoneyChanged += UpdateText;
        lastMoney = GameManager.Instance.Money;
        UpdateText(GameManager.Instance.Money);
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnMoneyChanged -= UpdateText;
        }
    }

    private void UpdateText(double money)
    {
        moneyText.text = NumberFormatter.FormatMoney(money);
        // Only bounce when money goes up, not when spending it or ascending
        if (money > lastMoney && moneyPunch != null)
        {
            moneyPunch.Punch(0.1f);
        }
        lastMoney = money;
    }
}
