using UnityEngine;

public class PlayArea : MonoBehaviour
{
    public static PlayArea Instance { get; private set; }

    private RectTransform panelRect;
    private readonly Vector3[] corners = new Vector3[4];

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        panelRect = (RectTransform)transform;
    }

    // Returns the world X position of the panel's left edge
    public float GetMaxWorldX(Camera cam)
    {
        panelRect.GetWorldCorners(corners);
        float leftEdgeScreenX = corners[0].x;
        return cam.ScreenToWorldPoint(new Vector3(leftEdgeScreenX, 0f, 0f)).x;
    }
}
