using UnityEngine;

public class ScalePunch : MonoBehaviour
{
    [SerializeField] private float duration = 0.15f;

    private Vector3 baseScale;
    private float t = 1f;
    private float amount;

    void Awake()
    {
        baseScale = transform.localScale;
    }

    public void Punch(float strength = 0.15f)
    {
        amount = strength;
        t = 0f;
    }

    void Update()
    {
        if (t >= 1f) return;

        t += Time.unscaledDeltaTime / duration;
        float k = Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI);   // 0 -> 1 -> 0
        transform.localScale = baseScale * (1f + amount * k);

        if (t >= 1f) transform.localScale = baseScale;
    }
}