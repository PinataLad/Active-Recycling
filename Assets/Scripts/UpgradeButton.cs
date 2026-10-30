using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UpgradeButton : MonoBehaviour
{
    [SerializeField] private UpgradeData upgrade;
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI costText;

    private Button button;

    void Start()
    {
        if (upgrade == null)
        {
            Debug.LogError("UpgradeButton on " + name + " has no UpgradeData assigned!");
            return;
        }

        button = GetComponent<Button>();
        button.onClick.AddListener(OnClicked);
        GameManager.Instance.OnMoneyChanged += Refresh;

        if (iconImage != null && upgrade.Icon != null)
        {
            iconImage.sprite = upgrade.Icon;
        }

        Refresh(GameManager.Instance.Money);
    }

    void OnDestroy()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(OnClicked);
        }
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnMoneyChanged -= Refresh;
        }
    }

    private void OnClicked()
    {
        if (GameManager.Instance.TryPurchaseUpgrade(upgrade))
        {
            AudioManager.PlaySfx(Sfx.Purchase);
        }
    }

    private void Refresh(double money)
    {
        GameManager gm = GameManager.Instance;

        if (gm.IsMaxed(upgrade))
        {
            titleText.text = upgrade.DisplayName;
            costText.text = "MAX";
            button.interactable = false;
            return;
        }

        int level = gm.GetUpgradeLevel(upgrade);
        titleText.text = upgrade.MaxLevel == 1
            ? upgrade.DisplayName
            : $"{upgrade.DisplayName} (Lv {level})";

        // Stays greyed out until its required upgrade (for example "Unlock Cans") is bought
        if (!gm.IsAvailable(upgrade))
        {
            costText.text = "Locked";
            button.interactable = false;
            return;
        }

        double cost = gm.GetUpgradeCost(upgrade);
        costText.text = NumberFormatter.FormatMoney(cost);
        button.interactable = money >= cost;
    }
}