using UnityEngine;

public class JunkDrag : MonoBehaviour
{
    private Rigidbody2D rb;
    private Collider2D col;
    private Camera cam;

    public bool IsDragging { get; private set; }
    public ConveyorBelt CurrentBelt { get; set; }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        cam = Camera.main;
    }

    public void Grab()
    {
        IsDragging = true;

        // Prevent falling while held, and cancel any existing motion
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;
    }

    public void Release()
    {
        IsDragging = false;
        rb.gravityScale = 1f;   // falls again (a belt will take over if it's on one)
    }

    public void MoveTo(Vector2 target)
    {
        rb.MovePosition(ClampToPlayArea(target));
    }

    private Vector2 ClampToPlayArea(Vector2 target)
    {
        if (PlayArea.Instance != null)
        {
            float maxX = PlayArea.Instance.GetMaxWorldX(cam) - col.bounds.extents.x;
            target.x = Mathf.Min(target.x, maxX);
        }
        return target;
    }
}
