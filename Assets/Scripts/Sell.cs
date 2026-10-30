using TMPro;
using UnityEngine;

public class Sell : MonoBehaviour
{
    [SerializeField] private TextMeshPro counterText;
    [SerializeField] private GameObject bonusPrefab;
    [SerializeField] private Transform[] bonusSlots;
    [SerializeField] private int startingThreshold = 10;
    [SerializeField] private int thresholdGrowth = 5;
    [SerializeField] private int minimumThreshold = 3;
    [SerializeField] private ScalePunch machinePunch;

    private int loadedCount;
    private int threshold;
    private GameObject[] slotItems;

    // The threshold after seller upgrades, never below the minimum
    private int EffectiveThreshold =>
        Mathf.Max(minimumThreshold, threshold - GameManager.Instance.ThresholdReduction);

    void Start()
    {
        slotItems = new GameObject[bonusSlots.Length];
        ResetMachine();

        GameManager.Instance.OnStatsChanged += UpdateCounter;
        GameManager.Instance.OnAscended += ResetMachine;
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnStatsChanged -= UpdateCounter;
            GameManager.Instance.OnAscended -= ResetMachine;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Junk")) return;

        Junk junk = other.GetComponent<Junk>();

        if (junk != null)
        {
            double sellValue = GameManager.Instance.GetJunkSellValue(junk.Type, junk.Value);
            GameManager.Instance.AddMoney(sellValue);
            AudioManager.PlaySfx(Sfx.Sell);
            if (machinePunch != null) machinePunch.Punch();

            loadedCount++;
            if (loadedCount >= EffectiveThreshold)
            {
                loadedCount = 0;
                threshold += thresholdGrowth;
                SpawnBonus();
            }
            UpdateCounter();
        }

        Destroy(other.gameObject);
    }

    private void ResetMachine()
    {
        loadedCount = 0;
        threshold = startingThreshold;
        UpdateCounter();
    }

    private void SpawnBonus()
    {
        // Put the bonus in the first empty slot
        for (int i = 0; i < slotItems.Length; i++)
        {
            if (slotItems[i] == null)
            {
                slotItems[i] = Instantiate(bonusPrefab, bonusSlots[i].position, Quaternion.identity);
                AudioManager.PlaySfx(Sfx.BonusSpawn);
                return;
            }
        }
        // All slots full: no bonus this time (the counter still resets)
    }

    private void UpdateCounter()
    {
        counterText.text = $"{loadedCount}/{EffectiveThreshold}";
    }
}
