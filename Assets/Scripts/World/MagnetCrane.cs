using System.Collections;
using UnityEngine;

// JunCo's Magnet Crane: carries the player from the top down to the Spawn after respawning.
// It is a hidden child of the Spawn prefab and only shows up during the respawn animation.
public class MagnetCrane : MonoBehaviour
{
    [SerializeField] float startHeight = 8f;      // how far above the drop-off point the crane starts
    [SerializeField] float lowerDuration = 5f;    // length of the respawn animation in seconds
    [SerializeField] Vector2 hookOffset = new Vector2(0f, -1f);   // where the player hangs, relative to the crane
    [SerializeField] float leaveDuration = 1f;    // time to move back up after dropping the player

    Vector2 startPosition;
    Vector2 endPosition;

    // Step 1: teleport the crane (holding the player) to its start position high above the spawn
    public void PickUp(PlayerState player, Vector2 dropPosition)
    {
        endPosition = dropPosition - hookOffset;
        startPosition = endPosition + Vector2.up * startHeight;

        gameObject.SetActive(true);
        transform.position = startPosition;

        player.Rb.velocity = Vector2.zero;
        player.Rb.bodyType = RigidbodyType2D.Kinematic;   // physics won't move the player while held
        player.Rb.position = startPosition + hookOffset;
        player.transform.position = startPosition + hookOffset;
    }

    // Step 2: lower the crane (and the player) to the spawn
    public IEnumerator Lower(PlayerState player)
    {
        float time = 0f;
        while (time < lowerDuration)
        {
            time += Time.fixedDeltaTime;
            Vector2 cranePosition = Vector2.Lerp(startPosition, endPosition, Mathf.SmoothStep(0f, 1f, time / lowerDuration));
            transform.position = cranePosition;
            player.Rb.MovePosition(cranePosition + hookOffset);
            yield return new WaitForFixedUpdate();
        }
    }

    // Step 3: drop the player and move back up out of sight
    public void Release(PlayerState player)
    {
        player.Rb.bodyType = RigidbodyType2D.Dynamic;
        player.Rb.velocity = Vector2.zero;
        StartCoroutine(Leave());
    }

    IEnumerator Leave()
    {
        Vector2 from = transform.position;
        float time = 0f;
        while (time < leaveDuration)
        {
            time += Time.deltaTime;
            transform.position = Vector2.Lerp(from, startPosition, time / leaveDuration);
            yield return null;
        }
        gameObject.SetActive(false);
    }
}
