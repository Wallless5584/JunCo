using UnityEngine;

// Shot by the Incinerator upgrade. Explodes on the first solid thing it touches:
// - destroys Wooden Obstacles and trash inside the explosion hitbox (1 x 1 units by default)
// - launches the player away from the explosion if they are close enough (rocket jump)
[RequireComponent(typeof(Rigidbody2D))]
public class Fireball : MonoBehaviour
{
    [SerializeField] float lifetime = 3f;   // destroyed after this many seconds if it hits nothing

    [Header("Explosion")]
    [SerializeField] Vector2 explosionHitbox = new Vector2(1f, 1f);
    [SerializeField] float propelRadius = 2f;    // the player is launched if closer than this
    [SerializeField] float propelSpeed = 10f;    // launch speed

    Rigidbody2D rb;
    PlayerState shooter;
    bool exploded;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector2 velocity, PlayerState fromPlayer)
    {
        shooter = fromPlayer;
        rb.velocity = velocity;
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (exploded || other.isTrigger) return;                                  // ignore trigger zones
        if (shooter != null && other.attachedRigidbody == shooter.Rb) return;     // ignore the player who shot it
        Explode();
    }

    void Explode()
    {
        exploded = true;
        Vector2 center = transform.position;

        // Destroy obstacles and trash inside the explosion hitbox (only runs once per explosion)
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, explosionHitbox, 0f);
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("WoodenObstacle"))
            {
                WoodenObstacle obstacle = hit.GetComponent<WoodenObstacle>();
                if (obstacle != null) obstacle.Break();
            }
            else if (hit.CompareTag("Trash") || hit.CompareTag("MetalTrash"))
            {
                TrashItem trash = hit.GetComponent<TrashItem>();
                if (trash != null) trash.Remove();
            }
        }

        // Launch the player away from the explosion (direction depends on where the explosion is)
        if (shooter != null && shooter.CanAct)
        {
            Vector2 away = shooter.Rb.position - center;
            if (away.magnitude < propelRadius)
            {
                Vector2 direction = away.sqrMagnitude > 0.0001f ? away.normalized : Vector2.up;
                shooter.Propel(direction * propelSpeed);
            }
        }

        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, explosionHitbox);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, propelRadius);
    }
}
