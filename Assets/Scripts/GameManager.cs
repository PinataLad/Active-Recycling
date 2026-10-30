using System;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public event Action<double> OnMoneyChanged;
    public event Action OnStatsChanged;   // limit, count, multipliers, upgrade levels
    public event Action OnAscended;       // fired after an ascension reset

    [Header("Upgrades")]
    [Tooltip("Drag EVERY UpgradeData asset here so saved levels can be matched back to assets.")]
    [SerializeField] private UpgradeData[] allUpgrades;

    [Header("Ascension")]
    [Tooltip("Earn this much in one run to get your first star")]
    [SerializeField] private double starRequirement = 5000;
    [Tooltip("Each star adds this much to the permanent multiplier (0.1 = +10%)")]
    [SerializeField] private double multiplierPerStar = 0.1;

    [Header("Saving")]
    [SerializeField] private float autoSaveInterval = 30f;

    private const int BaseJunkLimit = 10;
    private const string SaveKey = "ActiveRecyclingSave";

    // ---------- State ----------
    public double Money { get; private set; }
    public double TotalEarnedThisRun { get; private set; }
    public int TotalStars { get; private set; }

    // ---------- Values derived from upgrades (see RecalculateStats) ----------
    public double CashMultiplier { get; private set; } = 1;
    public int JunkLimit { get; private set; } = BaseJunkLimit;
    public int ThresholdReduction { get; private set; }
    public float BonusDurationBonus { get; private set; }
    public double BonusStrengthBonus { get; private set; }
    public float DropDelayReduction { get; private set; }
    public int DropperCount { get; private set; } = 1;
    public int GrabLimit { get; private set; } = 1;

    private readonly double[] junkValueBonus = new double[Enum.GetValues(typeof(JunkType)).Length];
    private readonly bool[] junkUnlocked = new bool[Enum.GetValues(typeof(JunkType)).Length];

    // ---------- Temporary bonuses ----------
    public double BonusMultiplier { get; private set; }
    public int ActiveBonusCount { get; private set; }

    // ---------- Multipliers ----------
    public double AscensionMultiplier => GetAscensionMultiplier(TotalStars);
    public double TotalMultiplier => (CashMultiplier + BonusMultiplier) * AscensionMultiplier;

    // ---------- Junk ----------
    public int JunkCount { get; private set; }
    public bool CanSpawnJunk => JunkCount < JunkLimit;

    // ---------- Ascension info ----------
    public double StarRequirement => starRequirement;

    public int PendingStars
    {
        get
        {
            if (starRequirement <= 0) return 0;
            return (int)Math.Floor(Math.Sqrt(TotalEarnedThisRun / starRequirement));
        }
    }

    private readonly Dictionary<UpgradeData, int> upgradeLevels = new Dictionary<UpgradeData, int>();
    private float saveTimer;
    private bool savingDisabled;

    void Awake()
    {
        // Make sure there is only one instance of GameManager
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Load here so every other script's Start() sees the loaded values
        Load();
        RecalculateStats();   // also runs with no save, to set the starting unlocks
    }

    void Update()
    {
        saveTimer += Time.unscaledDeltaTime;
        if (saveTimer >= autoSaveInterval)
        {
            saveTimer = 0f;
            Save();
        }
    }

    void OnApplicationPause(bool paused)
    {
        if (paused) Save();
    }

    void OnApplicationQuit()
    {
        Save();
    }

    // ---------- Money ----------

    public void AddMoney(double amount)
    {
        Money += amount;
        if (amount > 0) TotalEarnedThisRun += amount;
        OnMoneyChanged?.Invoke(Money);
    }

    public bool TrySpendMoney(double amount)
    {
        if (Money < amount) return false;

        Money -= amount;
        OnMoneyChanged?.Invoke(Money);
        return true;
    }

    public double GetJunkSellValue(JunkType type, double baseValue)
    {
        return (baseValue + junkValueBonus[(int)type]) * TotalMultiplier;
    }

    public bool IsJunkUnlocked(JunkType type)
    {
        return junkUnlocked[(int)type];
    }

    // ---------- Temporary bonuses ----------

    public void AddBonusMultiplier(double amount)
    {
        BonusMultiplier += amount;
        ActiveBonusCount++;
        OnStatsChanged?.Invoke();
    }

    public void RemoveBonusMultiplier(double amount)
    {
        BonusMultiplier -= amount;
        ActiveBonusCount--;

        // With no bonuses left, snap to exactly zero to wipe out any rounding drift
        if (ActiveBonusCount <= 0)
        {
            ActiveBonusCount = 0;
            BonusMultiplier = 0;
        }
        OnStatsChanged?.Invoke();
    }

    // ---------- Junk tracking ----------

    public void RegisterJunk()
    {
        JunkCount++;
        OnStatsChanged?.Invoke();
    }

    public void UnregisterJunk()
    {
        JunkCount--;
        OnStatsChanged?.Invoke();
    }

    // ---------- Upgrades ----------

    public int GetUpgradeLevel(UpgradeData upgrade)
    {
        return upgradeLevels.TryGetValue(upgrade, out int level) ? level : 0;
    }

    public bool IsMaxed(UpgradeData upgrade)
    {
        return upgrade.MaxLevel > 0 && GetUpgradeLevel(upgrade) >= upgrade.MaxLevel;
    }

    // False while the upgrade's required upgrade hasn't been bought
    public bool IsAvailable(UpgradeData upgrade)
    {
        return upgrade.Requires == null || GetUpgradeLevel(upgrade.Requires) > 0;
    }

    public double GetUpgradeCost(UpgradeData upgrade)
    {
        return upgrade.GetCost(GetUpgradeLevel(upgrade));
    }

    public bool TryPurchaseUpgrade(UpgradeData upgrade)
    {
        if (IsMaxed(upgrade)) return false;
        if (!IsAvailable(upgrade)) return false;

        double cost = GetUpgradeCost(upgrade);
        if (Money < cost) return false;

        upgradeLevels[upgrade] = GetUpgradeLevel(upgrade) + 1;
        RecalculateStats();
        OnStatsChanged?.Invoke();

        // Spend last, so the money event fires after the level has updated
        TrySpendMoney(cost);
        Save();
        return true;
    }

    // Rebuilds every upgrade-driven value from scratch using the current levels
    private void RecalculateStats()
    {
        Array.Clear(junkValueBonus, 0, junkValueBonus.Length);
        Array.Clear(junkUnlocked, 0, junkUnlocked.Length);
        junkUnlocked[(int)JunkType.Cardboard] = true;   // always available

        CashMultiplier = 1;
        JunkLimit = BaseJunkLimit;
        ThresholdReduction = 0;
        BonusDurationBonus = 0;
        BonusStrengthBonus = 0;
        DropDelayReduction = 0;
        DropperCount = 1;
        GrabLimit = 1;

        foreach (KeyValuePair<UpgradeData, int> pair in upgradeLevels)
        {
            double total = pair.Key.EffectAmount * pair.Value;

            switch (pair.Key.Effect)
            {
                case UpgradeEffect.JunkValueBonus: junkValueBonus[(int)JunkType.Cardboard] += total; break;
                case UpgradeEffect.CanValueBonus: junkValueBonus[(int)JunkType.Can] += total; break;
                case UpgradeEffect.BottleValueBonus: junkValueBonus[(int)JunkType.Bottle] += total; break;
                case UpgradeEffect.UnlockCans: if (pair.Value > 0) junkUnlocked[(int)JunkType.Can] = true; break;
                case UpgradeEffect.UnlockBottles: if (pair.Value > 0) junkUnlocked[(int)JunkType.Bottle] = true; break;
                case UpgradeEffect.JunkLimit: JunkLimit += (int)total; break;
                case UpgradeEffect.CashMultiplier: CashMultiplier += total; break;
                case UpgradeEffect.SellerThreshold: ThresholdReduction += (int)total; break;
                case UpgradeEffect.BonusDuration: BonusDurationBonus += (float)total; break;
                case UpgradeEffect.BonusStrength: BonusStrengthBonus += total; break;
                case UpgradeEffect.DropDelay: DropDelayReduction += (float)total; break;
                case UpgradeEffect.ExtraDroppers: DropperCount += (int)total; break;
                case UpgradeEffect.GrabLimit: GrabLimit += (int)total; break;
            }
        }
    }

    // ---------- Ascension ----------

    public double GetAscensionMultiplier(int stars)
    {
        return 1 + stars * multiplierPerStar;
    }

    public bool TryAscend()
    {
        int stars = PendingStars;
        if (stars < 1) return false;

        TotalStars += stars;

        // Reset the run
        Money = 0;
        TotalEarnedThisRun = 0;
        upgradeLevels.Clear();
        RecalculateStats();

        // Junk, bonus items, and the sell machine listen for this and clean themselves up
        OnAscended?.Invoke();
        OnMoneyChanged?.Invoke(Money);
        OnStatsChanged?.Invoke();

        Save();
        return true;
    }

    // ---------- Saving ----------

    [Serializable]
    private class SaveData
    {
        public double money;
        public double totalEarnedThisRun;
        public int totalStars;
        public List<string> upgradeNames = new List<string>();
        public List<int> upgradeLevels = new List<int>();
    }

    // Public so a UI button can call it from the Inspector
    public void Save()
    {
        if (savingDisabled) return;

        SaveData data = new SaveData
        {
            money = Money,
            totalEarnedThisRun = TotalEarnedThisRun,
            totalStars = TotalStars
        };

        foreach (KeyValuePair<UpgradeData, int> pair in upgradeLevels)
        {
            data.upgradeNames.Add(pair.Key.name);   // the asset's file name
            data.upgradeLevels.Add(pair.Value);
        }

        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }

    private void Load()
    {
        if (!PlayerPrefs.HasKey(SaveKey)) return;

        SaveData data;
        try
        {
            data = JsonUtility.FromJson<SaveData>(PlayerPrefs.GetString(SaveKey));
        }
        catch (Exception e)
        {
            Debug.LogWarning("Could not read save data, starting fresh. " + e.Message);
            return;
        }
        if (data == null) return;

        Money = data.money;
        TotalEarnedThisRun = data.totalEarnedThisRun;
        TotalStars = data.totalStars;

        upgradeLevels.Clear();
        for (int i = 0; i < data.upgradeNames.Count; i++)
        {
            UpgradeData upgrade = FindUpgradeByName(data.upgradeNames[i]);
            if (upgrade == null)
            {
                Debug.LogWarning("Saved upgrade not found in All Upgrades: " + data.upgradeNames[i]);
                continue;
            }
            upgradeLevels[upgrade] = data.upgradeLevels[i];
        }
    }

    private UpgradeData FindUpgradeByName(string upgradeName)
    {
        foreach (UpgradeData upgrade in allUpgrades)
        {
            if (upgrade != null && upgrade.name == upgradeName) return upgrade;
        }
        return null;
    }

#if UNITY_EDITOR
    [ContextMenu("Debug: Add 1,000 Money")]
    private void DebugAddThousand() { AddMoney(1000); }

    [ContextMenu("Debug: Add 1,000,000 Money")]
    private void DebugAddMillion() { AddMoney(1000000); }

    [ContextMenu("Debug: Delete Save")]
    private void DebugDeleteSave()
    {
        savingDisabled = true;   // otherwise it would re-save when Play mode stops
        PlayerPrefs.DeleteKey(SaveKey);
        PlayerPrefs.Save();
        Debug.Log("Save deleted. Saving is off until you re-enter Play mode.");
    }
#endif
}