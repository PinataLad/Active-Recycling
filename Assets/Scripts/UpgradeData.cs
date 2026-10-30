using UnityEngine;

public enum UpgradeEffect
{
    JunkValueBonus,     // 0: now means CARDBOARD value (name kept so old assets don't break)
    JunkLimit,
    CashMultiplier,
    SellerThreshold,
    BonusDuration,
    BonusStrength,
    CanValueBonus,
    BottleValueBonus,
    UnlockCans,
    UnlockBottles,
    DropDelay,          // seconds removed from the drop interval
    ExtraDroppers,
    GrabLimit
}

[CreateAssetMenu(fileName = "NewUpgrade", menuName = "Active Recycling/Upgrade")]
public class UpgradeData : ScriptableObject
{
    [SerializeField] private string displayName = "New Upgrade";
    [SerializeField] private Sprite icon;
    [SerializeField] private UpgradeEffect effect;
    [SerializeField] private double effectAmount = 1;
    [SerializeField] private double baseCost = 10;
    [Tooltip("Cost is multiplied by this each level. 1 = constant cost.")]
    [SerializeField] private double costGrowth = 1.0;
    [Tooltip("0 = unlimited levels")]
    [SerializeField] private int maxLevel = 1;
    [Tooltip("Optional: this upgrade stays locked until the required one is bought")]
    [SerializeField] private UpgradeData requires;

    public string DisplayName => displayName;
    public Sprite Icon => icon;
    public UpgradeEffect Effect => effect;
    public double EffectAmount => effectAmount;
    public int MaxLevel => maxLevel;
    public UpgradeData Requires => requires;

    public double GetCost(int level)
    {
        return System.Math.Floor(baseCost * System.Math.Pow(costGrowth, level));
    }
}
