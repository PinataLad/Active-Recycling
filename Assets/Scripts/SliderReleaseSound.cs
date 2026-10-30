using UnityEngine;
using UnityEngine.EventSystems;

public class SliderReleaseSound : MonoBehaviour, IPointerUpHandler
{
    [SerializeField] private Sfx sound = Sfx.ButtonClick;

    public void OnPointerUp(PointerEventData eventData)
    {
        AudioManager.PlaySfx(sound);
    }
}