using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class AscensionUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI buttonLabel;
    [SerializeField] private GameObject confirmPanel;
    [SerializeField] private TextMeshProUGUI confirmText;
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;
    [SerializeField] private ScalePunch ascendPunch;
    private bool wasReady;

    private Button openButton;
    private bool initialized;

    void Start()
    {
        openButton = GetComponent<Button>();
        openButton.onClick.AddListener(OpenConfirm);
        yesButton.onClick.AddListener(ConfirmAscend);
        noButton.onClick.AddListener(CloseConfirm);

        GameManager.Instance.OnMoneyChanged += HandleMoneyChanged;
        GameManager.Instance.OnStatsChanged += Refresh;

        confirmPanel.SetActive(false);
        Refresh();
    }

    void OnDestroy()
    {
        if (openButton != null) openButton.onClick.RemoveListener(OpenConfirm);
        if (yesButton != null) yesButton.onClick.RemoveListener(ConfirmAscend);
        if (noButton != null) noButton.onClick.RemoveListener(CloseConfirm);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnMoneyChanged -= HandleMoneyChanged;
            GameManager.Instance.OnStatsChanged -= Refresh;
        }
    }

    private void HandleMoneyChanged(double money)
    {
        Refresh();
    }

    private void Refresh()
    {
        GameManager gm = GameManager.Instance;
        int pending = gm.PendingStars;

        openButton.interactable = pending >= 1;

        if (pending >= 1)
        {
            buttonLabel.text = $"Ascend (+{pending} star{(pending == 1 ? "" : "s")})";
        }
        else
        {
            buttonLabel.text = $"Ascend (earn {NumberFormatter.FormatMoney(gm.StarRequirement)})";
        }

        bool ready = pending >= 1;
        if (ready && !wasReady && initialized)
        {
            AudioManager.PlaySfx(Sfx.StarReady);
            if (ascendPunch != null) ascendPunch.Punch(0.12f);
        }
        wasReady = ready;
        initialized = true;

        if (pending >= 1)
        {
            buttonLabel.text = $"Ascend (+{pending} star{(pending == 1 ? "" : "s")})";
        }
        else
        {
            buttonLabel.text = $"Ascend (earn {NumberFormatter.FormatMoney(gm.StarRequirement)})";
        }

        // Keep the popup's numbers current if it's open
        if (confirmPanel.activeSelf && pending >= 1)
        {
            confirmText.text =
                $"Ascend for {pending} star{(pending == 1 ? "" : "s")}?\n" +
                $"Permanent multiplier: {NumberFormatter.FormatMultiplier(gm.AscensionMultiplier)} " +
                $"> {NumberFormatter.FormatMultiplier(gm.GetAscensionMultiplier(gm.TotalStars + pending))}\n\n" +
                "All of your money and upgrades will reset!";
        }
    }

    private void OpenConfirm()
    {
        confirmPanel.SetActive(true);
        Refresh();
    }

    private void CloseConfirm()
    {
        confirmPanel.SetActive(false);
    }

    private void ConfirmAscend()
    {
        if (GameManager.Instance.TryAscend())
        {
            AudioManager.PlaySfx(Sfx.Ascend);
            CloseConfirm();
        }
    }
}