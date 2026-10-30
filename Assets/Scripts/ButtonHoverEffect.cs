using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private float hoverScale = 1.04f;
    [SerializeField] private bool playSound = true;

    private Vector3 baseScale;
    private Button button;

    void Awake()
    {
        baseScale = transform.localScale;
        button = GetComponent<Button>();
    }

    void OnDisable()
    {
        transform.localScale = baseScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (button != null && !button.interactable) return;
        transform.localScale = baseScale * hoverScale;
        if (playSound) AudioManager.PlaySfx(Sfx.Hover);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = baseScale;
    }
}
