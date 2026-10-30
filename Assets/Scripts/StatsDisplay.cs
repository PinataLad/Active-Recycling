using TMPro;
using UnityEngine;

public class StatsDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI limitText;
    [SerializeField] private TextMeshProUGUI multiplierText;
    [SerializeField] private TextMeshProUGUI bonusText;

    void Start()
    {
        GameManager.Instance.OnStatsChanged += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnStatsChanged -= Refresh;
        }
    }

    private void Refresh()
    {
        GameManager gm = GameManager.Instance;

        limitText.text = $"Limit: {gm.JunkCount}/{gm.JunkLimit}";
        multiplierText.text = $"Mult: {NumberFormatter.FormatMultiplier(gm.TotalMultiplier)}";

        if (gm.ActiveBonusCount == 0)
        {
            bonusText.text = "Bonus: N/A";
        }
        else
        {
            bonusText.text = $"Bonus: +{NumberFormatter.FormatMultiplier(gm.BonusMultiplier)} ({gm.ActiveBonusCount} active)";
        }
    }
}