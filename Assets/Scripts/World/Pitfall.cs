using UnityEngine;

// The player dies when touching this trigger.
public class Pitfall : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (PlayerState.FromCollider(other) != null && GameManager.Instance != null)
            GameManager.Instance.KillPlayer();
    }
}
