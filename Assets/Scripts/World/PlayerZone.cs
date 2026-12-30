using UnityEngine;

// Base class for trigger areas the player can walk into (Recycler, Shop, Unique Items).
// Update() only runs while the player is inside, so many zones in a level cost almost nothing.
public abstract class PlayerZone : MonoBehaviour
{
    protected PlayerState player;   // null when the player is not inside

    protected virtual void Awake()
    {
        enabled = false;   // trigger messages still arrive while disabled
    }

    protected void OnTriggerEnter2D(Collider2D other)
    {
        PlayerState entering = PlayerState.FromCollider(other);
        if (entering == null) return;
        player = entering;
        enabled = true;
        OnPlayerEnter();
    }

    protected void OnTriggerExit2D(Collider2D other)
    {
        if (player == null || PlayerState.FromCollider(other) == null) return;
        OnPlayerExit();
        player = null;
        enabled = false;
    }

    protected virtual void OnPlayerEnter() { }
    protected virtual void OnPlayerExit() { }
}
