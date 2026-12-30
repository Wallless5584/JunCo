using UnityEngine;

// Marks where the player starts and respawns. The GameManager finds it by its "Spawn" tag.
public class SpawnPoint : MonoBehaviour
{
    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, Vector3.one);
    }
}
