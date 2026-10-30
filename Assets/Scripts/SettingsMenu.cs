using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private TextMeshProUGUI sfxValueText;
    [SerializeField] private Button closeButton;

    [Header("Quit")]
    [SerializeField] private Button quitButton;
    [SerializeField] private GameObject quitConfirmPanel;
    [SerializeField] private Button quitYesButton;
    [SerializeField] private Button quitNoButton;

    private Button openButton;

    void Start()
    {
        openButton = GetComponent<Button>();
        openButton.onClick.AddListener(Open);
        closeButton.onClick.AddListener(Close);
        sfxSlider.onValueChanged.AddListener(OnSliderChanged);

        quitButton.onClick.AddListener(OpenQuitConfirm);
        quitYesButton.onClick.AddListener(QuitGame);
        quitNoButton.onClick.AddListener(CloseQuitConfirm);

        // Show the saved volume without triggering the listener
        float volume = AudioManager.Instance != null ? AudioManager.Instance.SfxVolume : 1f;
        sfxSlider.SetValueWithoutNotify(volume);
        UpdateLabel(volume);

        quitConfirmPanel.SetActive(false);
        settingsPanel.SetActive(false);
    }

    void OnDestroy()
    {
        if (openButton != null) openButton.onClick.RemoveListener(Open);
        if (closeButton != null) closeButton.onClick.RemoveListener(Close);
        if (sfxSlider != null) sfxSlider.onValueChanged.RemoveListener(OnSliderChanged);
        if (quitButton != null) quitButton.onClick.RemoveListener(OpenQuitConfirm);
        if (quitYesButton != null) quitYesButton.onClick.RemoveListener(QuitGame);
        if (quitNoButton != null) quitNoButton.onClick.RemoveListener(CloseQuitConfirm);
    }

    private void Open()
    {
        settingsPanel.SetActive(true);
    }

    private void Close()
    {
        quitConfirmPanel.SetActive(false);   // confirmation
        settingsPanel.SetActive(false);
    }

    private void OpenQuitConfirm()
    {
        quitConfirmPanel.SetActive(true);    // confirmation
    }

    private void CloseQuitConfirm()
    {
        quitConfirmPanel.SetActive(false);   // confirmation
    }

    private void QuitGame()
    {
        // Make sure progress is stored before the game closes
        GameManager.Instance.Save();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnSliderChanged(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetSfxVolume(value);
        UpdateLabel(value);
    }

    private void UpdateLabel(float value)
    {
        sfxValueText.text = $"SFX Volume: {Mathf.RoundToInt(value * 100f)}%";
    }
}