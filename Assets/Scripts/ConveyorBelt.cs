using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class ConveyorBelt : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private float centeringStrength = 5f;

    // Runs once when the component is first added: make the collider a trigger
    void Reset()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Junk")) return;

        JunkDrag junk = other.GetComponent<JunkDrag>();
        if (junk != null)
        {
            // The newest belt the junk touches takes control of it
            junk.CurrentBelt = this;
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Junk")) return;

        JunkDrag junk = other.GetComponent<JunkDrag>();
        Rigidbody2D rb = other.attachedRigidbody;
        if (junk == null || rb == null) return;

        // Safety net: if nothing owns this junk yet, claim it
        if (junk.CurrentBelt == null) junk.CurrentBelt = this;

        // Only the owning belt moves the junk
        if (junk.CurrentBelt != this) return;
        if (junk.IsDragging) return;

        Vector2 direction = transform.right;   // the way the belt moves
        Vector2 up = transform.up;             // the belt's "sideways" axis

        // Signed distance from the junk to the belt's center line
        float offset = Vector2.Dot((Vector2)transform.position - rb.position, up);

        rb.gravityScale = 0f;
        rb.linearVelocity = direction * speed + up * (offset * centeringStrength);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Junk")) return;

        JunkDrag junk = other.GetComponent<JunkDrag>();
        Rigidbody2D rb = other.attachedRigidbody;
        if (junk == null || rb == null) return;

        // If another belt has already taken over, leave the junk alone
        if (junk.CurrentBelt != this) return;

        junk.CurrentBelt = null;

        // JunkDrag handles gravity while dragging
        if (junk.IsDragging) return;

        rb.gravityScale = 1f;   // truly off every belt: fall again
    }
}