using UnityEngine;

public class BonusItem : MonoBehaviour
{
    [SerializeField] private double multiplierBonus = 0.25;
    [SerializeField] private float duration = 60f;
    [SerializeField] private float blinkTime = 5f;

    private SpriteRenderer sr;
    private float timeLeft;
    private double appliedBonus;
    private bool applied;
    private bool warned;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        GameManager gm = GameManager.Instance;
        timeLeft = duration + gm.BonusDurationBonus;
        appliedBonus = multiplierBonus + gm.BonusStrengthBonus;

        gm.AddBonusMultiplier(appliedBonus);
        gm.OnAscended += HandleAscended;
        applied = true;
    }

    void Update()
    {
        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0f)
        {
            AudioManager.PlaySfx(Sfx.BonusExpire);
            Destroy(gameObject);
            return;
        }

        // Blink during the last few seconds as a warning
        if (timeLeft < blinkTime)
        {
            if (!warned)
            { 
                warned = true; 
                AudioManager.PlaySfx(Sfx.BonusWarning); 
            }
            sr.enabled = Mathf.FloorToInt(timeLeft * 4f) % 2 == 0;
        }
    }

    void OnDestroy()
    {
        if (GameManager.Instance == null) return;

        GameManager.Instance.OnAscended -= HandleAscended;

        if (applied)
        {
            GameManager.Instance.RemoveBonusMultiplier(appliedBonus);
        }
    }

    private void HandleAscended()
    {
        Destroy(gameObject);
    }
}