using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UIButtonSound : MonoBehaviour
{
    [SerializeField] private Sfx sound = Sfx.ButtonClick;

    void Start()
    {
        GetComponent<Button>().onClick.AddListener(() => AudioManager.PlaySfx(sound));
    }
}
