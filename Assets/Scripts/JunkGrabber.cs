using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class JunkGrabber : MonoBehaviour
{
    [Tooltip("How close the cursor must pass to a junk to sweep it up (world units)")]
    [SerializeField] private float sweepRadius = 0.35f;

    private class HeldJunk
    {
        public JunkDrag junk;
        public Vector2 offset;   // where the junk sits relative to the cursor
    }

    private readonly List<HeldJunk> held = new List<HeldJunk>();
    private Camera cam;
    private bool pressing;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        // Forget junk that was sold or destroyed while we were holding it
        held.RemoveAll(h => h.junk == null);

        if (Input.GetMouseButtonDown(0))
        {
            // A click on the UI (shop, popup) must never grab junk behind it
            pressing = !IsPointerOverUI();
            if (pressing) Capture(GetMouseWorld(), 0.05f);
        }
        else if (pressing && Input.GetMouseButton(0) && GameManager.Instance.GrabLimit > 1)
        {
            // Sweeping is only available once the player owns the upgrade
            Capture(GetMouseWorld(), sweepRadius);
        }

        if (Input.GetMouseButtonUp(0))
        {
            ReleaseAll();
            pressing = false;
        }
    }

    void FixedUpdate()
    {
        Vector2 mouse = GetMouseWorld();

        foreach (HeldJunk h in held)
        {
            if (h.junk == null) continue;   // destroyed since the last Update
            h.junk.MoveTo(mouse + h.offset);
        }
    }

    private void Capture(Vector2 center, float radius)
    {
        int limit = GameManager.Instance.GrabLimit;
        if (held.Count >= limit) return;

        int before = held.Count;

        foreach (Collider2D hit in Physics2D.OverlapCircleAll(center, radius))
        {
            if (held.Count >= limit) return;
            if (!hit.CompareTag("Junk")) continue;

            JunkDrag junk = hit.GetComponent<JunkDrag>();
            if (junk == null || junk.IsDragging) continue;

            junk.Grab();
            held.Add(new HeldJunk
            {
                junk = junk,
                offset = (Vector2)junk.transform.position - center
            });
        }

        // One sound per capture, however many junk were picked up
        if (held.Count > before) AudioManager.PlaySfx(Sfx.Grab);
    }

    private void ReleaseAll()
    {
        if (held.Count > 0) AudioManager.PlaySfx(Sfx.Release);

        foreach (HeldJunk h in held)
        {
            if (h.junk != null) h.junk.Release();
        }
        held.Clear();
    }

    private bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }

    private Vector2 GetMouseWorld()
    {
        return cam.ScreenToWorldPoint(Input.mousePosition);
    }
}
