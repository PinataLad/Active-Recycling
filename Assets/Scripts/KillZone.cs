using UnityEngine;

public class KillZone : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Junk"))
        {
            Destroy(other.gameObject);
        }
    }
}