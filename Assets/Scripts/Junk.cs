using UnityEngine;

public enum JunkType
{
    Cardboard,
    Can,
    Bottle
}

public class Junk : MonoBehaviour
{
    [SerializeField] private JunkType type = JunkType.Cardboard;
    [SerializeField] private double value = 1;

    public JunkType Type => type;
    public double Value => value;

    void OnEnable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegisterJunk();
            GameManager.Instance.OnAscended += HandleAscended;
        }
    }

    void OnDisable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.UnregisterJunk();
            GameManager.Instance.OnAscended -= HandleAscended;
        }
    }

    private void HandleAscended()
    {
        Destroy(gameObject);
    }
}